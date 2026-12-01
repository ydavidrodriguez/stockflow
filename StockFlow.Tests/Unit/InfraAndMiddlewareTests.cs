using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using StockFlow.Api.Helpers;
using StockFlow.Api.Middleware;
using StockFlow.Api.Services;
using StockFlow.Application.Settings;
using StockFlow.Infrastructure.Services;

namespace StockFlow.Tests.Unit;

public class InfraAndMiddlewareTests
{
    [Fact]
    public void JweHelper_EncryptYDecrypt_RedondeaPayloadCorrectamente()
    {
        var key = RandomNumberGenerator.GetBytes(32);
        var original = "{\"hola\":\"mundo\",\"valor\":123}";

        var encrypted = JweHelper.Encrypt(original, key);
        var decrypted = JweHelper.Decrypt(encrypted, key);

        Assert.Equal(original, decrypted);
        Assert.Throws<ArgumentException>(() => JweHelper.Decrypt("invalido", key));
    }

    [Fact]
    public async Task JweEncryptionMiddleware_DescifraRequestYCifraResponseConJwtSessionKey()
    {
        var jwtSvc = new JwtTokenService(Options.Create(new JwtOptions
        {
            Issuer = "StockFlow",
            Audience = "Clients",
            Key = "CLAVE_SUPER_SECRETA_DE_PRUEBA_32_BYTES_MIN",
            ExpiresMinutes = 60
        }));

        var (token, expiresAt) = jwtSvc.GenerateToken(
            Guid.NewGuid(),
            "test@stockflow.co",
            "Tester",
            "Admin",
            new Dictionary<string, string> { ["empresa"] = "Siesa" });

        Assert.True(expiresAt > DateTime.UtcNow);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        var sessionKeyB64 = jwt.Claims.First(c => c.Type == "SessionKey").Value;
        var keyBytes = Convert.FromBase64String(sessionKeyB64);

        var encryptedReq = JweHelper.Encrypt("{\"sku\":\"ABC\"}", keyBytes);
        string? capturedBody = null;

        var middleware = new JweEncryptionMiddleware(async ctx =>
        {
            using var reader = new StreamReader(ctx.Request.Body);
            capturedBody = await reader.ReadToEndAsync();
            ctx.Response.StatusCode = 200;
            ctx.Response.ContentType = "application/json";
            await ctx.Response.WriteAsync("{\"ok\":true}");
        });

        var context = new DefaultHttpContext();
        context.Request.Path = "/api/productos";
        context.Request.Headers.Authorization = $"Bearer {token}";
        context.Request.ContentType = "text/plain";
        var reqBytes = Encoding.UTF8.GetBytes(encryptedReq);
        context.Request.Body = new MemoryStream(reqBytes);
        context.Request.ContentLength = reqBytes.Length;
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        Assert.Equal("{\"sku\":\"ABC\"}", capturedBody);
        Assert.Equal("text/plain", context.Response.ContentType);

        context.Response.Body.Position = 0;
        var encryptedResp = await new StreamReader(context.Response.Body).ReadToEndAsync();
        Assert.Equal("{\"ok\":true}", JweHelper.Decrypt(encryptedResp, keyBytes));
    }

    [Fact]
    public async Task JweEncryptionMiddleware_SinSessionKeyORutaExcluida_PasaTransparente()
    {
        var called = false;
        var middleware = new JweEncryptionMiddleware(ctx =>
        {
            called = true;
            ctx.Response.StatusCode = 200;
            return Task.CompletedTask;
        });

        var ctxHealth = new DefaultHttpContext();
        ctxHealth.Request.Path = "/api/health";
        await middleware.InvokeAsync(ctxHealth);
        Assert.True(called);

        called = false;
        var ctxNoAuth = new DefaultHttpContext();
        ctxNoAuth.Request.Path = "/api/productos";
        await middleware.InvokeAsync(ctxNoAuth);
        Assert.True(called);
    }

    [Fact]
    public void UserContext_LeeClaimsCorrectamente()
    {
        var userId = Guid.NewGuid();
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, "Admin")
        ], "TestAuth");

        var accessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };

        var userContext = new UserContext(accessor);
        Assert.True(userContext.IsAuthenticated);
        Assert.Equal(userId, userContext.UserId);
        Assert.True(userContext.IsInRole("Admin"));
        Assert.False(userContext.IsInRole("User"));
    }

    [Fact]
    public void DateRangeService_CalculaRangoUtcYHoraLocal()
    {
        var svc = new DateRangeService();
        var (inicio1, fin1) = svc.GetUtcRangeForLocalDate(new DateTime(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc));
        Assert.Equal(TimeSpan.FromDays(1), fin1 - inicio1);

        var (inicio2, fin2) = svc.GetUtcRangeForLocalDate(new DateTime(2026, 6, 15, 14, 30, 0, DateTimeKind.Utc));
        Assert.Equal(TimeSpan.FromDays(1), fin2 - inicio2);

        var (inicio3, fin3) = svc.GetUtcRangeForLocalDate(new DateTime(2026, 6, 15, 10, 0, 0, DateTimeKind.Local));
        Assert.Equal(TimeSpan.FromDays(1), fin3 - inicio3);

        Assert.NotEqual(default, svc.GetNowLocal());
    }
}

