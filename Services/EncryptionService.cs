using System;
using System.Security.Cryptography;
using System.Text;

namespace P2PChatter.Services
{
    public class EncryptionService
    {
        private const int KeySize = 256;
        private const int NonceSize = 12;
        private const int TagSize = 16;

        /// <summary>
        /// Encrypt text using AES-256-GCM
        /// </summary>
        public (byte[] ciphertext, byte[] nonce, byte[] tag) Encrypt(string plaintext, byte[] key)
        {
            var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
            var nonce = new byte[NonceSize];
            var tag = new byte[TagSize];
            var ciphertext = new byte[plaintextBytes.Length];

            RandomNumberGenerator.Fill(nonce);

            using var aesGcm = new AesGcm(key, TagSize);
            aesGcm.Encrypt(nonce, plaintextBytes, ciphertext, tag);

            return (ciphertext, nonce, tag);
        }

        /// <summary>
        /// Decrypt ciphertext using AES-256-GCM
        /// </summary>
        public string Decrypt(byte[] ciphertext, byte[] nonce, byte[] tag, byte[] key)
        {
            var plaintext = new byte[ciphertext.Length];

            using var aesGcm = new AesGcm(key, TagSize);
            aesGcm.Decrypt(nonce, ciphertext, tag, plaintext);

            return Encoding.UTF8.GetString(plaintext);
        }

        /// <summary>
        /// Generate a random encryption key
        /// </summary>
        public byte[] GenerateKey()
        {
            var key = new byte[KeySize / 8]; // 256 bits = 32 bytes
            RandomNumberGenerator.Fill(key);
            return key;
        }

        /// <summary>
        /// Generate key pair for asymmetric encryption (simplified RSA-like)
        /// In production, use actual ECDH key exchange
        /// </summary>
        public (string publicKey, string privateKey) GenerateKeyPair()
        {
            using var rsa = RSA.Create(2048);
            var publicKey = Convert.ToBase64String(rsa.ExportRSAPublicKey());
            var privateKey = Convert.ToBase64String(rsa.ExportRSAPrivateKey());
            return (publicKey, privateKey);
        }

        /// <summary>
        /// Encrypt message for P2P transmission
        /// Returns Base64-encoded encrypted data
        /// </summary>
        public string EncryptMessage(string message, byte[] key)
        {
            var (ciphertext, nonce, tag) = Encrypt(message, key);
            
            // Combine nonce + tag + ciphertext
            var combined = new byte[nonce.Length + tag.Length + ciphertext.Length];
            Buffer.BlockCopy(nonce, 0, combined, 0, nonce.Length);
            Buffer.BlockCopy(tag, 0, combined, nonce.Length, tag.Length);
            Buffer.BlockCopy(ciphertext, 0, combined, nonce.Length + tag.Length, ciphertext.Length);

            return Convert.ToBase64String(combined);
        }

        /// <summary>
        /// Decrypt Base64-encoded message
        /// </summary>
        public string DecryptMessage(string encryptedMessage, byte[] key)
        {
            var combined = Convert.FromBase64String(encryptedMessage);
            
            // Extract nonce, tag, and ciphertext
            var nonce = new byte[NonceSize];
            var tag = new byte[TagSize];
            var ciphertext = new byte[combined.Length - NonceSize - TagSize];

            Buffer.BlockCopy(combined, 0, nonce, 0, NonceSize);
            Buffer.BlockCopy(combined, NonceSize, tag, 0, TagSize);
            Buffer.BlockCopy(combined, NonceSize + TagSize, ciphertext, 0, ciphertext.Length);

            return Decrypt(ciphertext, nonce, tag, key);
        }

        /// <summary>
        /// Hash data using SHA256
        /// </summary>
        public string HashData(string data)
        {
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
            return Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Verify data hash
        /// </summary>
        public bool VerifyHash(string data, string hash)
        {
            var computedHash = HashData(data);
            return computedHash == hash;
        }
    }
}
