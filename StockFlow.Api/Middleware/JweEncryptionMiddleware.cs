using System.IdentityModel.Tokens.Jwt;
using System.Text;
using StockFlow.Api.Helpers;

namespace StockFlow.Api.Middleware;

public class JweEncryptionMiddleware
{
    private readonly RequestDelegate _next;

    public JweEncryptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLowerInvariant();
        if (path == null
            || path.Contains("/login")
            || path.Contains("/health")
            || path.Contains("/upload")
            || path.Contains("swagger"))
        {
            await _next(context);
            return;
        }

        // 1. Obtener la SessionKey desde el JWT
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
        string? sessionKeyBase64 = null;
        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var tokenStr = authHeader.Substring("Bearer ".Length).Trim();
            var handler = new JwtSecurityTokenHandler();
            if (handler.CanReadToken(tokenStr))
            {
                var jwtToken = handler.ReadJwtToken(tokenStr);
                sessionKeyBase64 = jwtToken.Claims.FirstOrDefault(c => c.Type == "SessionKey")?.Value;
            }
        }

        if (string.IsNullOrEmpty(sessionKeyBase64))
        {
            await _next(context);
            return;
        }

        var keyBytes = Convert.FromBase64String(sessionKeyBase64);

        // 2. Desencriptar el body entrante si es un JWE (text/plain que empieza por "ey")
        if (context.Request.ContentLength > 0
            && context.Request.ContentType != null
            && context.Request.ContentType.Contains("text/plain"))
        {
            context.Request.EnableBuffering();
            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
            var encryptedBody = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            if (encryptedBody.StartsWith("ey"))
            {
                try
                {
                    var decryptedJson = JweHelper.Decrypt(encryptedBody, keyBytes);
                    var requestStream = new MemoryStream(Encoding.UTF8.GetBytes(decryptedJson));
                    context.Request.Body = requestStream;
                    context.Request.ContentType = "application/json";
                    context.Request.ContentLength = requestStream.Length;
                }
                catch
                {
                    // Ignorar errores de descifrado y dejar continuar el pipeline
                }
            }
        }

        // 3. Encriptar la respuesta JSON saliente
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        context.Response.Body = originalBodyStream;
        responseBody.Seek(0, SeekOrigin.Begin);

        if (responseBody.Length > 0
            && context.Response.ContentType != null
            && context.Response.ContentType.Contains("application/json")
            && context.Response.StatusCode >= 200
            && context.Response.StatusCode < 300)
        {
            var jsonResponse = await new StreamReader(responseBody).ReadToEndAsync();
            var encryptedResponse = JweHelper.Encrypt(jsonResponse, keyBytes);
            context.Response.ContentType = "text/plain";
            await context.Response.WriteAsync(encryptedResponse);
        }
        else
        {
            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);
        }
    }
}

