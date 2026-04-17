using System;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;

namespace SunExpert.DniSigning
{
    /// <summary>
    /// Firma datos arbitrarios (por ejemplo, un PDF) en formato CMS/PKCS#7 detached
    /// usando un certificado X509 con clave privada (DNIe).
    /// </summary>
    public static class DniCmsSigner
    {
        public static byte[] SignDetached(byte[] data, X509Certificate2 cert)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (cert == null) throw new ArgumentNullException(nameof(cert));
            if (!cert.HasPrivateKey) throw new ArgumentException("El certificado no tiene clave privada.", nameof(cert));

            var contentInfo = new ContentInfo(data);
            var signedCms = new SignedCms(contentInfo, detached: true);

            var cmsSigner = new CmsSigner(SubjectIdentifierType.IssuerAndSerialNumber, cert)
            {
                IncludeOption = X509IncludeOption.EndCertOnly
            };

            signedCms.ComputeSignature(cmsSigner);
            return signedCms.Encode();
        }
    }
}
