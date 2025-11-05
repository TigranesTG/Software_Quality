using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class Encryption
{
    // Gebruik een veilige, 256-bit sleutel (32 bytes)
    private static readonly byte[] Key = Encoding.UTF8.GetBytes("HolyMolyWhyDoesThisHaveToBeSoLon"); // 32 chars
    private static readonly byte[] IV = Encoding.UTF8.GetBytes("WhatTheSkibidy??"); // 16 chars voor AES

    public static string Encrypt(string plainText)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Key;
            aes.IV = IV;
            aes.Padding = PaddingMode.PKCS7;

            using MemoryStream memoryStream = new MemoryStream();
            using CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write);
            using (StreamWriter writer = new StreamWriter(cryptoStream))
            {
                writer.Write(plainText);
            }

            return Convert.ToBase64String(memoryStream.ToArray());
        }
    }

    public static string Decrypt(string encryptedText)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Key;
            aes.IV = IV;
            aes.Padding = PaddingMode.PKCS7;

            byte[] buffer = Convert.FromBase64String(encryptedText);

            using MemoryStream memoryStream = new MemoryStream(buffer);
            using CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using StreamReader reader = new StreamReader(cryptoStream);
            return reader.ReadToEnd();
        }
    }
}
