using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.IO;

namespace SunExpert.DniSigning
{
    public static class DniCertificateSelector
    {
        /// <summary>
        /// Busca certificados RENIEC con clave privada en el almacén Personal del usuario actual
        /// y permite seleccionar uno de forma interactiva por consola.
        /// Útil para pruebas o herramientas de consola.
        /// </summary>
        public static X509Certificate2 SelectReniecCertificateInteractive()
        {
            var allReniec = GetReniecCertificates();
            if (allReniec.Count == 0)
            {
                Console.WriteLine("No se encontraron certificados RENIEC con clave privada.");
                return null;
            }

            Console.WriteLine("Certificados RENIEC disponibles:");
            for (int i = 0; i < allReniec.Count; i++)
            {
                Console.WriteLine($"{i}: {allReniec[i].Subject}");
            }

            Console.Write("Seleccione índice de certificado (ej. 0): ");
            var input = Console.ReadLine();
            if (!int.TryParse(input, out int index) || index < 0 || index >= allReniec.Count)
            {
                Console.WriteLine("Índice inválido.");
                return null;
            }

            return allReniec[index];
        }

        /// <summary>
        /// Selecciona automáticamente un certificado RENIEC por DNI (número de documento).
        /// Se busca en el Subject (CN, SERIALNUMBER=PNOPE-<dni>, etc.).
        /// Si preferFir es true, SOLO aceptamos certificados que contengan " FIR " en el Subject.
        /// </summary>
        public static X509Certificate2 SelectReniecCertificateByDni(string dni, bool preferFir = true)
        {
            if (string.IsNullOrWhiteSpace(dni))
                throw new ArgumentException("DNI no puede ser nulo o vacío.", nameof(dni));

            var allReniec = GetReniecCertificates();
            if (allReniec.Count == 0)
                throw new InvalidOperationException("No se encontraron certificados RENIEC con clave privada.");

            var matches = new List<X509Certificate2>();
            foreach (var cert in allReniec)
            {
                if (cert.Subject.IndexOf(dni, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    matches.Add(cert);
                }
            }

            if (matches.Count == 0)
            {
                throw new InvalidOperationException($"No se encontró certificado RENIEC asociado al DNI {dni}.");
            }

            if (preferFir)
            {
                foreach (var cert in matches)
                {
                    if (cert.Subject.IndexOf(" FIR ", StringComparison.OrdinalIgnoreCase) >= 0)
                        return cert;
                }

                // Si se pidió FIR y no hay ninguno, consideramos que no hay certificado válido.
                throw new InvalidOperationException($"No se encontró certificado RENIEC FIR asociado al DNI {dni}.");
            }

            // En caso no se prefiera FIR, devolvemos el primero que coincide.
            return matches[0];
        }

        private static List<X509Certificate2> GetReniecCertificates()
        {
            var result = new List<X509Certificate2>();
            var log = new List<string>();
            log.Add($"Buscando certificados en StoreName.My, StoreLocation.CurrentUser para el usuario: {Environment.UserName}");

            using (var store = new X509Store(StoreName.My, StoreLocation.CurrentUser))
            {
                try
                {
                    store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);
                    log.Add($"Almacén abierto. Número total de certificados encontrados: {store.Certificates.Count}");

                    foreach (var cert in store.Certificates)
                    {
                        string subject = cert.Subject;
                        string issuer = cert.Issuer;
                        bool hasPrivateKey = cert.HasPrivateKey;

                        // Log de cada certificado para depuración
                        log.Add($"-- Cert: '{subject}', Issuer: '{issuer}', HasPrivateKey: {hasPrivateKey}");

                        if (!hasPrivateKey)
                        {
                            continue;
                        }

                        if (issuer.IndexOf("RENIEC", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            log.Add($"**** CERTIFICADO RENIEC VÁLIDO ENCONTRADO: {subject} ****");
                            result.Add(cert);
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Add($"Error al abrir o leer el almacén de certificados: {ex}");
                }
            }

            log.Add($"Búsqueda finalizada. Certificados RENIEC válidos encontrados: {result.Count}");
            File.WriteAllText(Path.Combine(Path.GetTempPath(), "DniCertificateSelector_Log.txt"), string.Join(Environment.NewLine, log));

            return result;
        }
    }
}
