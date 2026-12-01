using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace StockFlow.Api.Helpers;

public static class JweHelper
{
    public static string Encrypt(string payload, byte[] key)
    {
        var header = new { alg = "dir", enc = "A256GCM" };
        string headerB64 = Base64UrlEncode(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(header)));
        string encKeyB64 = string.Empty;

        byte[] iv = new byte[12];
        RandomNumberGenerator.Fill(iv);

        byte[] plaintext = Encoding.UTF8.GetBytes(payload);
        byte[] ciphertext = new byte[plaintext.Length];
        byte[] tag = new byte[16];
        byte[] aad = Encoding.ASCII.GetBytes(headerB64);

        using (var aesGcm = new AesGcm(key, tag.Length))
        {
            aesGcm.Encrypt(iv, plaintext, ciphertext, tag, aad);
        }

        return $"{headerB64}.{encKeyB64}.{Base64UrlEncode(iv)}.{Base64UrlEncode(ciphertext)}.{Base64UrlEncode(tag)}";
    }

    public static string Decrypt(string jwe, byte[] key)
    {
        var parts = jwe.Split('.');
        if (parts.Length != 5) throw new ArgumentException("Invalid JWE format");

        byte[] aad = Encoding.ASCII.GetBytes(parts[0]);
        byte[] iv = Base64UrlDecode(parts[2]);
        byte[] ciphertext = Base64UrlDecode(parts[3]);
        byte[] tag = Base64UrlDecode(parts[4]);
        byte[] plaintext = new byte[ciphertext.Length];

        using (var aesGcm = new AesGcm(key, tag.Length))
        {
            aesGcm.Decrypt(iv, ciphertext, tag, plaintext, aad);
        }

        return Encoding.UTF8.GetString(plaintext);
    }

    private static string Base64UrlEncode(byte[] input)
    {
        var output = Convert.ToBase64String(input);
        return output.Split('=')[0].Replace('+', '-').Replace('/', '_');
    }

    private static byte[] Base64UrlDecode(string input)
    {
        var output = input.Replace('-', '+').Replace('_', '/');
        switch (output.Length % 4)
        {
            case 2: output += "=="; break;
            case 3: output += "="; break;
        }
        return Convert.FromBase64String(output);
    }
}

