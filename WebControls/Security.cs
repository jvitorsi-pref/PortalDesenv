using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PortalSiga.WebControls
{
    public class Security
    {
        public string EncryptString(string pStringToEncrypt)
        {
            //var obj = MD5.Create(pStringToEncrypt).Hash;
            //&?=
            //SHA512 - convert hash
            //https://emn178.github.io/online-tools/sha512.html

            byte[] inputByteArray;
            byte[] key = { };
            byte[] IV = { 10, 20, 30, 40, 50, 60, 70, 80 };
            string encryptionKey = "pmsa07xxaaa";

            key = Encoding.UTF8.GetBytes(encryptionKey.Substring(0, 8));
            DESCryptoServiceProvider des = new DESCryptoServiceProvider();
            inputByteArray = Encoding.UTF8.GetBytes(pStringToEncrypt);

            MemoryStream ms = new MemoryStream();
            CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(key, IV), CryptoStreamMode.Write);

            cs.Write(inputByteArray, 0, inputByteArray.Length);
            cs.FlushFinalBlock();

            return Convert.ToBase64String(ms.ToArray());
        }
        public string DecryptString(string pStringToDecrypt)
        {
            byte[] key = { };
            byte[] IV = { 10, 20, 30, 40, 50, 60, 70, 80 };
            byte[] inputByteArray = new byte[pStringToDecrypt.Length];
            string encryptionKey = "pmsa07xxaaa";

            key = Encoding.UTF8.GetBytes(encryptionKey.Substring(0, 8));
            DESCryptoServiceProvider des = new DESCryptoServiceProvider();
            inputByteArray = Convert.FromBase64String(pStringToDecrypt);

            MemoryStream ms = new MemoryStream();
            CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(key, IV), CryptoStreamMode.Write);
            
            cs.Write(inputByteArray, 0, inputByteArray.Length);
            cs.FlushFinalBlock();
            Encoding encoding = Encoding.UTF8;

            return encoding.GetString(ms.ToArray());
        }


    }
}