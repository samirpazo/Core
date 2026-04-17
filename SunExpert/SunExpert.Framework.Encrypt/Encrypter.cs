using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SunExpert.Framework.Encrypt
{
    public static class Encrypter
    {
        #region constantes
        private const string _cKey = "@cl4V3*/";
        private const string _cVec = "@cl4V3*/";
        #endregion
        /// <summary>
        /// Permite cifrar y descrifar contraseña segun SIGREHU DESKTOP
        /// </summary>
        /// <param name="password">Contraseña para encriptar</param>
        /// <returns></returns>
        public static string Encrypt(string password)
        {

            byte[] plaintext;


            plaintext = Encoding.UTF8.GetBytes(password);

            byte[] keys = Encoding.UTF8.GetBytes(_cKey);

            MemoryStream memdata = new MemoryStream();
            ICryptoTransform transform;
            DESCryptoServiceProvider des = new DESCryptoServiceProvider();
            des.Mode = CipherMode.CBC;


            transform = des.CreateEncryptor(keys, Encoding.UTF8.GetBytes(_cVec));

            CryptoStream encstream = new CryptoStream(memdata, transform, CryptoStreamMode.Write);

            encstream.Write(plaintext, 0, plaintext.Length);
            encstream.FlushFinalBlock();
            encstream.Close();

            password = Convert.ToBase64String(memdata.ToArray());

            return password;
        }
        /// <summary>
        /// Permite cifrar y descrifar contraseña segun SIGREHU DESKTOP
        /// </summary>
        /// <param name="password">Contraseña encriptada</param>
        /// <returns></returns>
        public static string Decrypt(string password)
        {
            if (password.Trim().Equals("")) return "";
            byte[] plaintext;

            plaintext = Convert.FromBase64String(password);

            byte[] keys = Encoding.UTF8.GetBytes(_cKey);

            MemoryStream memdata = new MemoryStream();
            ICryptoTransform transform;
            DESCryptoServiceProvider des = new DESCryptoServiceProvider();
            des.Mode = CipherMode.CBC;

            transform = des.CreateDecryptor(keys, Encoding.UTF8.GetBytes(_cVec));

            CryptoStream encstream = new CryptoStream(memdata, transform, CryptoStreamMode.Write);

            encstream.Write(plaintext, 0, plaintext.Length);
            encstream.FlushFinalBlock();
            encstream.Close();

            password = Encoding.UTF8.GetString(memdata.ToArray());

            return password;
        }

        /// Permite descrifar en algoritmo Des  en enc.Utf8     
        public static string DecryptD(string encryptedText)
        {
            if (string.IsNullOrWhiteSpace(encryptedText)) return "";

            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
                byte[] keyBytes = Encoding.UTF8.GetBytes(_cKey.Substring(0, 8));  // Asegura 8 bytes
                byte[] ivBytes = Encoding.UTF8.GetBytes(_cVec.Substring(0, 8));   // Asegura 8 bytes

                using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
                {
                    des.Mode = CipherMode.CBC;
                    des.Padding = PaddingMode.PKCS7;

                    using (ICryptoTransform decryptor = des.CreateDecryptor(keyBytes, ivBytes))
                    using (MemoryStream ms = new MemoryStream(encryptedBytes))
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    using (StreamReader sr = new StreamReader(cs, Encoding.UTF8))
                    {
                        return sr.ReadToEnd();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error al desencriptar: " + ex.Message);
                return null;
            }
        }
    }
}
