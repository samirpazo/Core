using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using iTextSharp.text.pdf.security;

namespace SunExpert.DniSigning
{
    /// <summary>
    /// Implementación de IExternalSignature que usa la clave RSA de un X509Certificate2
    /// (por ejemplo DNIe) para firmar hashes generados por iTextSharp.
    /// </summary>
    public class DniRsaExternalSignature : IExternalSignature
    {
        private readonly X509Certificate2 _cert;
        private readonly string _hashAlgorithm;

        public DniRsaExternalSignature(X509Certificate2 cert, string hashAlgorithm)
        {
            _cert = cert ?? throw new ArgumentNullException(nameof(cert));
            _hashAlgorithm = string.IsNullOrWhiteSpace(hashAlgorithm) ? "SHA-256" : hashAlgorithm;
        }

        public byte[] Sign(byte[] message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            using (RSA rsa = _cert.GetRSAPrivateKey())
            {
                if (rsa == null)
                    throw new InvalidOperationException("El certificado no tiene una clave RSA privada disponible.");

                // iTextSharp pasa los datos en claro. Calculamos el hash y firmamos el hash.
                string alg = _hashAlgorithm.Replace("-", string.Empty).ToUpperInvariant();
                HashAlgorithmName algName;
                switch (alg)
                {
                    case "SHA256":
                        algName = HashAlgorithmName.SHA256; break;
                    case "SHA384":
                        algName = HashAlgorithmName.SHA384; break;
                    case "SHA512":
                        algName = HashAlgorithmName.SHA512; break;
                    case "SHA1":
                    default:
                        algName = HashAlgorithmName.SHA1; break;
                }

                using (var hasher = HashAlgorithm.Create(algName.Name))
                {
                    if (hasher == null)
                        throw new InvalidOperationException($"No se pudo crear HashAlgorithm para {algName.Name}.");

                    byte[] hash = hasher.ComputeHash(message);
                    return rsa.SignHash(hash, algName, RSASignaturePadding.Pkcs1);
                }
            }
        }

        public string GetHashAlgorithm()
        {
            return _hashAlgorithm;
        }

        public string GetEncryptionAlgorithm()
        {
            return "RSA";
        }
    }
}
