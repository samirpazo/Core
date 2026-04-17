using Newtonsoft.Json;
using SunExpert.DniSignerHost.Class;
using SunExpert.DniSigning;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace SunExpert.DniSignerHost
{
    class Program
    {
        private const string Prefix = "http://127.0.0.1:8733/";
        private static X509Certificate2 _cachedCert;
        private static string _cachedDni;

        static void Main(string[] args)
        {
            // En modo Aplicación Windows no hay consola visible; evitamos usar Console.Title.
            Console.WriteLine($"Iniciando host de firma en {Prefix} ...");

            var listener = new HttpListener();
            listener.Prefixes.Add(Prefix);

            try
            {
                listener.Start();
            }
            catch (HttpListenerException ex)
            {
                Console.WriteLine("No se pudo iniciar HttpListener. Es posible que falte el permiso URLACL.");
                Console.WriteLine(ex.Message);
                Console.WriteLine("Ejemplo de comando (en consola admin):");
                Console.WriteLine($"netsh http add urlacl url={Prefix} user=USUARIO");
                // En modo Windows Application no hay consola visible ni ReadKey.
                return;
            }

            Console.WriteLine("Host listo. Endpoints disponibles:");
            Console.WriteLine("  POST /sign-electronic - Firma electrónica (solo visual)");
            Console.WriteLine("  POST /sign-digital    - Firma digital (visual + DNIe)");
            Console.WriteLine("  POST /sign-batch      - Firma masiva por lista de archivos (DNIe)");
            Console.WriteLine("  POST /list-files      - Listar archivos PDF de una carpeta");
            Console.WriteLine("  POST /get-file        - Obtener contenido de un archivo PDF");
            Console.WriteLine("  POST /create-circuit  - Crear circuito de firmas");
            Console.WriteLine("  POST /get-circuit     - Obtener estado de circuito");

            while (true)
            {
                var context = listener.GetContext();
                var request = context.Request;
                var response = context.Response;

                // CORS
                response.AddHeader("Access-Control-Allow-Origin", "*");
                response.AddHeader("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
                // Aceptamos headers antiguos y nuevos desde el frontend
                response.AddHeader("Access-Control-Allow-Headers", "Content-Type, X-Signature-Coordinates, X-Electronic-Signatures, X-Digital-Signature");

                var path = request.Url.AbsolutePath;

                // Endpoint simple para comprobar que el host está levantado
                if (request.HttpMethod == "GET" && path.Equals("/ping", StringComparison.OrdinalIgnoreCase))
                {
                    response.StatusCode = 200;
                    response.ContentType = "text/plain";
                    using (var writer = new StreamWriter(response.OutputStream))
                    {
                        writer.Write("SunExpert.DniSignerHost OK");
                    }
                    continue;
                }

                if (request.HttpMethod == "OPTIONS")
                {
                    response.StatusCode = 200;
                    response.OutputStream.Close();
                    continue;
                }

                if (request.HttpMethod == "POST")
                {
                    if (path.Equals("/sign-electronic", StringComparison.OrdinalIgnoreCase))
                    {
                        HandleElectronicSignature(context);
                    }
                    else if (path.Equals("/sign-digital", StringComparison.OrdinalIgnoreCase))
                    {
                        HandleDigitalSignature(context);
                    }
                    else if (path.Equals("/sign-batch", StringComparison.OrdinalIgnoreCase))
                    {
                        HandleBatchSignature(context);
                    }
                    else if (path.Equals("/list-files", StringComparison.OrdinalIgnoreCase))
                    {
                        HandleListFiles(context);
                    }
                    else if (path.Equals("/get-file", StringComparison.OrdinalIgnoreCase))
                    {
                        HandleGetFile(context);
                    }
                    else if (path.Equals("/create-circuit", StringComparison.OrdinalIgnoreCase))
                    {
                        HandleCreateCircuit(context);
                    }
                    else if (path.Equals("/get-circuit", StringComparison.OrdinalIgnoreCase))
                    {
                        HandleGetCircuit(context);
                    }
                    else
                    {
                        response.StatusCode = 404;
                        response.OutputStream.Close();
                    }
                }
                else
                {
                    response.StatusCode = 404;
                    response.OutputStream.Close();
                }
            }
        }

        // Simulación de base de datos en memoria para circuitos
        private static Dictionary<string, SignatureCircuit> _circuits = new Dictionary<string, SignatureCircuit>();

        private static void HandleCreateCircuit(HttpListenerContext context)
        {
            try
            {
                string requestBody;
                using (var reader = new StreamReader(context.Request.InputStream))
                {
                    requestBody = reader.ReadToEnd();
                }

                var circuit = JsonConvert.DeserializeObject<SignatureCircuit>(requestBody);
                if (circuit == null || string.IsNullOrWhiteSpace(circuit.FolderPath) || circuit.Signers == null || circuit.Signers.Count == 0)
                {
                    throw new InvalidOperationException("Datos de circuito inválidos.");
                }

                circuit.CircuitId = Guid.NewGuid().ToString();
                circuit.Status = "Pending";
                circuit.CurrentStep = 1; // Empieza en el paso 1 (orden 1)
                
                foreach(var signer in circuit.Signers)
                {
                    signer.Status = "Pending";
                }

                _circuits[circuit.CircuitId] = circuit;

                // AQUÍ SE DEBERÍA NOTIFICAR AL PRIMER USUARIO
                // Como este es un host local, la notificación real (SignalR) debe ser manejada por el backend principal (API)
                // o este host debe llamar a un endpoint del API para disparar la notificación.
                // Por ahora, solo devolvemos el ID del circuito creado.

                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";
                context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                using (var writer = new StreamWriter(context.Response.OutputStream))
                {
                    writer.Write(JsonConvert.SerializeObject(new { circuitId = circuit.CircuitId, message = "Circuito creado. Notificar al primer firmante." }));
                }
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                using (var writer = new StreamWriter(context.Response.OutputStream))
                {
                    writer.Write(JsonConvert.SerializeObject(new { error = ex.Message }));
                }
            }
        }

        private static void HandleGetCircuit(HttpListenerContext context)
        {
            try
            {
                string requestBody;
                using (var reader = new StreamReader(context.Request.InputStream))
                {
                    requestBody = reader.ReadToEnd();
                }
                
                var requestData = JsonConvert.DeserializeObject<Dictionary<string, string>>(requestBody);
                string circuitId = null;
                if (requestData != null && requestData.ContainsKey("circuitId"))
                {
                    circuitId = requestData["circuitId"];
                }

                if (string.IsNullOrWhiteSpace(circuitId) || !_circuits.ContainsKey(circuitId))
                {
                    throw new KeyNotFoundException("Circuito no encontrado.");
                }

                var circuit = _circuits[circuitId];

                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";
                context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                using (var writer = new StreamWriter(context.Response.OutputStream))
                {
                    writer.Write(JsonConvert.SerializeObject(circuit));
                }
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                using (var writer = new StreamWriter(context.Response.OutputStream))
                {
                    writer.Write(JsonConvert.SerializeObject(new { error = ex.Message }));
                }
            }
        }

        private static void HandleGetFile(HttpListenerContext context)
        {
            try
            {
                string requestBody;
                using (var reader = new StreamReader(context.Request.InputStream))
                {
                    requestBody = reader.ReadToEnd();
                }

                var requestData = JsonConvert.DeserializeObject<Dictionary<string, string>>(requestBody);
                string filePath = null;
                if (requestData != null && requestData.ContainsKey("path"))
                {
                    filePath = requestData["path"];
                }

                if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                {
                    context.Response.StatusCode = 404;
                    context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                    context.Response.OutputStream.Close();
                    return;
                }

                var bytes = File.ReadAllBytes(filePath);
                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/pdf";
                context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                context.Response.OutputStream.Write(bytes, 0, bytes.Length);
                context.Response.OutputStream.Close();
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                using (var writer = new StreamWriter(context.Response.OutputStream))
                {
                    writer.Write(JsonConvert.SerializeObject(new { error = ex.Message }));
                }
            }
        }

        private static void HandleListFiles(HttpListenerContext context)
        {
            try
            {
                string requestBody;
                using (var reader = new StreamReader(context.Request.InputStream))
                {
                    requestBody = reader.ReadToEnd();
                }

                // Avoid dynamic to prevent CS0656 error if Microsoft.Csharp is missing
                var requestData = JsonConvert.DeserializeObject<Dictionary<string, string>>(requestBody);
                string folderPath = null;
                if (requestData != null && requestData.ContainsKey("folderPath"))
                {
                    folderPath = requestData["folderPath"];
                }

                if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                {
                    throw new DirectoryNotFoundException("Carpeta no válida o no existe.");
                }

                var pdfFiles = Directory.GetFiles(folderPath, "*.pdf", SearchOption.TopDirectoryOnly);
                var resultList = new List<object>();

                foreach (var file in pdfFiles)
                {
                    // Excluir firmados
                    if (file.EndsWith("_signed.pdf", StringComparison.OrdinalIgnoreCase)) continue;

                    resultList.Add(new 
                    { 
                        name = Path.GetFileName(file),
                        path = file,
                        // Podríamos devolver tamaño, fecha, etc.
                    });
                }

                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";
                context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                
                using (var writer = new StreamWriter(context.Response.OutputStream))
                {
                    writer.Write(JsonConvert.SerializeObject(resultList));
                }
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                using (var writer = new StreamWriter(context.Response.OutputStream))
                {
                    writer.Write(JsonConvert.SerializeObject(new { error = ex.Message }));
                }
            }
        }

        private static void HandleBatchSignature(HttpListenerContext context)
        {
            try
            {
                string requestBody;
                using (var reader = new StreamReader(context.Request.InputStream))
                {
                    requestBody = reader.ReadToEnd();
                }

                var batchRequest = JsonConvert.DeserializeObject<BatchSignRequest>(requestBody);
                if (batchRequest == null || batchRequest.Files == null || batchRequest.Files.Count == 0)
                {
                    throw new InvalidOperationException("Datos de solicitud masiva inválidos o lista de archivos vacía.");
                }

                // DNI OBLIGATORIO
                if (string.IsNullOrWhiteSpace(batchRequest.Dni))
                {
                    throw new InvalidOperationException("Debe proporcionar el DNI del firmante.");
                }

                // Obtener certificado (una sola vez para todo el lote)
                if (_cachedCert == null || !string.Equals(_cachedDni, batchRequest.Dni, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Buscando certificado RENIEC FIR para DNI {batchRequest.Dni}...");
                    _cachedCert = DniCertificateSelector.SelectReniecCertificateByDni(batchRequest.Dni, preferFir: true);
                    _cachedDni = batchRequest.Dni;
                }

                var responseObj = new BatchSignResponse
                {
                    TotalFiles = batchRequest.Files.Count,
                    SignedCount = 0,
                    ErrorCount = 0
                };

                foreach (var item in batchRequest.Files)
                {
                    try
                    {
                        if (!File.Exists(item.FilePath))
                        {
                            throw new FileNotFoundException($"Archivo no encontrado: {item.FilePath}");
                        }

                        // Evitar firmar archivos ya firmados si se pasan por error
                        if (item.FilePath.EndsWith("_signed.pdf", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        Console.WriteLine($"Firmando: {Path.GetFileName(item.FilePath)}");
                        var pdfBytes = File.ReadAllBytes(item.FilePath);

                        // Configuración de firma específica para este archivo
                        int page = 1;
                        double x = 50, y = 50, w = 200, h = 70;

                        if (item.SignatureConfig != null)
                        {
                            page = item.SignatureConfig.Page > 0 ? item.SignatureConfig.Page : 1;
                            x = item.SignatureConfig.X;
                            y = item.SignatureConfig.Y;
                            w = item.SignatureConfig.Width;
                            h = item.SignatureConfig.Height;
                        }

                        // Si no es visible, ponemos dimensiones a 0
                        if (!item.Visible)
                        {
                            w = 0; h = 0;
                        }
                        
                        // FIRMAR
                        // IMPORTANTE: Si el archivo ya existe (porque es una segunda firma en el circuito),
                        // debemos leer ESE archivo, no el original si estamos sobreescribiendo.
                        // En este flujo simple, leemos el archivo de entrada (que puede ser el original o uno ya firmado)
                        // y guardamos en un nuevo nombre o sobreescribimos.
                        
                        // Lógica para circuito:
                        // Si el archivo se llama "doc.pdf", la primera firma genera "doc_signed.pdf".
                        // La segunda firma debería tomar "doc_signed.pdf" y generar "doc_signed.pdf" (sobreescribir)
                        // O generar "doc_signed_2.pdf".
                        // Para simplificar y cumplir el requerimiento de "circuito", asumiremos que el usuario
                        // selecciona la carpeta donde están los archivos A FIRMAR.
                        
                        // Si el archivo de entrada YA tiene el sufijo _signed, lo sobreescribimos para acumular firmas.
                        // Si NO tiene el sufijo, creamos uno nuevo con _signed.
                        
                        string outputFilePath;
                        if (item.FilePath.EndsWith("_signed.pdf", StringComparison.OrdinalIgnoreCase))
                        {
                            outputFilePath = item.FilePath; // Sobreescribir para acumular
                        }
                        else
                        {
                            outputFilePath = Path.Combine(
                                Path.GetDirectoryName(item.FilePath),
                                Path.GetFileNameWithoutExtension(item.FilePath) + "_signed.pdf"
                            );
                        }

                        var signedPdf = PdfPadesSigner.SignPdfAt(pdfBytes, _cachedCert, page, x, y, w, h);

                        File.WriteAllBytes(outputFilePath, signedPdf);
                        
                        responseObj.SignedCount++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error firmando {Path.GetFileName(item.FilePath)}: {ex.Message}");
                        responseObj.ErrorCount++;
                        responseObj.Errors.Add($"{Path.GetFileName(item.FilePath)}: {ex.Message}");
                    }
                }

                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";
                context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                
                using (var writer = new StreamWriter(context.Response.OutputStream))
                {
                    writer.Write(JsonConvert.SerializeObject(responseObj));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en firma masiva:");
                Console.WriteLine(ex.ToString());

                context.Response.StatusCode = 500;
                context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                using (var writer = new StreamWriter(context.Response.OutputStream))
                {
                    writer.Write(JsonConvert.SerializeObject(new { error = ex.Message }));
                }
            }
        }

        private static void HandleElectronicSignature(HttpListenerContext context)
        {
            try
            {
                using (var ms = new MemoryStream())
                {
                    context.Request.InputStream.CopyTo(ms);
                    var pdfBytes = ms.ToArray();

                    if (pdfBytes.Length == 0)
                    {
                        throw new InvalidOperationException("El cuerpo de la solicitud está vacío.");
                    }

                    // RECIBIR COORDENADAS (opcional, para logging o metadata)
                    // Nuevo: el editor envía 'X-Electronic-Signatures';
                    // mantenemos compatibilidad con 'X-Signature-Coordinates'.
                    var electronicHeader = context.Request.Headers["X-Electronic-Signatures"];
                    var legacyHeader = context.Request.Headers["X-Signature-Coordinates"];
                    var headerToUse = !string.IsNullOrEmpty(electronicHeader) ? electronicHeader : legacyHeader;

                    if (!string.IsNullOrEmpty(headerToUse))
                    {
                        var coordinates = JsonConvert.DeserializeObject<SignatureCoordinate[]>(headerToUse);
                        Console.WriteLine($"Firma electrónica con {coordinates.Length} firma(s):");
                        foreach (var coord in coordinates)
                        {
                            Console.WriteLine($"  Página {coord.Page}: X={coord.X:F2}, Y={coord.Y:F2}, W={coord.Width:F2}, H={coord.Height:F2}");
                        }
                    }

                    // El PDF YA VIENE CON LAS IMÁGENES insertadas desde el frontend
                    // Solo lo devolvemos tal cual (o puedes guardarlo, enviarlo por email, etc.)

                    context.Response.StatusCode = 200;
                    context.Response.ContentType = "application/pdf";
                    context.Response.AddHeader("X-Signature-Type", "ELECTRONIC");
                    context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                    context.Response.OutputStream.Write(pdfBytes, 0, pdfBytes.Length);
                    context.Response.OutputStream.Close();

                    Console.WriteLine($"Firma electrónica generada ({pdfBytes.Length} bytes).");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en firma electrónica:");
                Console.WriteLine(ex.ToString());

                context.Response.StatusCode = 500;
                context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                using (var writer = new StreamWriter(context.Response.OutputStream))
                {
                    writer.Write(ex.Message);
                }
            }
        }
        // FIRMA DIGITAL (visual + criptográfica DNIe)
        private static void HandleDigitalSignature(HttpListenerContext context)
        {
            try
            {
                using (var ms = new MemoryStream())
                {
                    context.Request.InputStream.CopyTo(ms);
                    var pdfBytes = ms.ToArray();

                    if (pdfBytes.Length == 0)
                    {
                        throw new InvalidOperationException("El cuerpo de la solicitud está vacío.");
                    }

                    // RECIBIR COORDENADAS PARA LA FIRMA DIGITAL
                    // Nuevo: el editor envía un solo objeto en 'X-Digital-Signature'.
                    // Mantenemos compatibilidad con 'X-Signature-Coordinates' (array).
                    var digitalHeader = context.Request.Headers["X-Digital-Signature"];
                    var legacyHeader = context.Request.Headers["X-Signature-Coordinates"];

                    SignatureCoordinate digitalCoord = null;

                    if (!string.IsNullOrEmpty(digitalHeader))
                    {
                        try
                        {
                            // Puede venir como objeto o como array con un solo elemento
                            var trimmed = digitalHeader.TrimStart();
                            if (trimmed.StartsWith("["))
                            {
                                var arr = JsonConvert.DeserializeObject<SignatureCoordinate[]>(digitalHeader);
                                if (arr != null && arr.Length > 0) digitalCoord = arr[0];
                            }
                            else
                            {
                                digitalCoord = JsonConvert.DeserializeObject<SignatureCoordinate>(digitalHeader);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error al deserializar X-Digital-Signature: " + ex.Message);
                        }
                    }

                    if (digitalCoord == null && !string.IsNullOrEmpty(legacyHeader))
                    {
                        try
                        {
                            var arr = JsonConvert.DeserializeObject<SignatureCoordinate[]>(legacyHeader);
                            if (arr != null && arr.Length > 0) digitalCoord = arr[0];
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error al deserializar X-Signature-Coordinates: " + ex.Message);
                        }
                    }

                    if (digitalCoord != null)
                    {
                        Console.WriteLine("Firma digital en coordenadas:");
                        Console.WriteLine($"  Página {digitalCoord.Page}: X={digitalCoord.X:F2}, Y={digitalCoord.Y:F2}, W={digitalCoord.Width:F2}, H={digitalCoord.Height:F2}");
                    }

                    // DNI OBLIGATORIO para evitar interacción por consola
                    string dni = context.Request.QueryString["dni"];
                    if (string.IsNullOrWhiteSpace(dni))
                    {
                        throw new InvalidOperationException("Debe proporcionar el DNI del firmante en la URL (?dni=XXXXXXXX).");
                    }

                    if (_cachedCert == null || !string.Equals(_cachedDni, dni, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"Buscando certificado RENIEC FIR para DNI {dni}...");
                        _cachedCert = DniCertificateSelector.SelectReniecCertificateByDni(dni, preferFir: true);
                        _cachedDni = dni;
                    }

                    // Determinar página y rectángulo de firma
                    int page = 1;
                    double x = 50, y = 50, w = 200, h = 70;

                    if (digitalCoord != null)
                    {
                        page = digitalCoord.Page > 0 ? digitalCoord.Page : 1;
                        x = digitalCoord.X;
                        y = digitalCoord.Y;
                        w = digitalCoord.Width;
                        h = digitalCoord.Height;
                    }
                    else
                    {
                        // Fallback: querystring "page" o página 1 con rectángulo fijo
                        var pageStr = context.Request.QueryString["page"];
                        if (!string.IsNullOrWhiteSpace(pageStr) && int.TryParse(pageStr, out var p) && p > 0)
                        {
                            page = p;
                        }
                    }

                    // FIRMAR DIGITALMENTE el PDF (que ya tiene las firmas visuales)
                    var signedPdf = PdfPadesSigner.SignPdfAt(pdfBytes, _cachedCert, page, x, y, w, h);

                    context.Response.StatusCode = 200;
                    context.Response.ContentType = "application/pdf";
                    context.Response.AddHeader("X-Signature-Type", "DIGITAL");
                    context.Response.AddHeader("X-Signature-Format", "PDF-PADES");
                    context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                    context.Response.OutputStream.Write(signedPdf, 0, signedPdf.Length);
                    context.Response.OutputStream.Close();

                    Console.WriteLine($"Firma digital generada ({signedPdf.Length} bytes).");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en firma digital:");
                Console.WriteLine(ex.ToString());

                context.Response.StatusCode = 500;
                context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                using (var writer = new StreamWriter(context.Response.OutputStream))
                {
                    writer.Write(ex.Message);
                }
            }
        }
    }
}
