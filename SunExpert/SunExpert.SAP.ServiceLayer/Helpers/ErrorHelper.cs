using System.Text.Json;
using System.Text.Json.Nodes;
using SunExpert.SAP.ServiceLayer.Models;

namespace SunExpert.SAP.ServiceLayer.Helpers
{
    public class ErrorHelper
    {
        private readonly Dictionary<string, string> _errorMessages;

        public ErrorHelper(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("No se encontró el archivo de errores.", filePath);

            var json = File.ReadAllText(filePath);
            _errorMessages = JsonSerializer.Deserialize<Dictionary<string, string>>(json)
                              ?? new Dictionary<string, string>();
        }

        /// <summary>
        /// Obtiene el mensaje traducido o el mensaje crudo si aplica.
        /// </summary>
        public string GetMessageFromException(string exceptionMessage)
        {
            // Si es un error estructurado en JSON
            if (IsStructuredError(exceptionMessage, out string? specialMessage))
                return specialMessage ?? GetDefaultMessage();

            // Búsqueda tradicional
            foreach (var kvp in _errorMessages)
            {
                if (exceptionMessage.Contains(kvp.Key))
                    return kvp.Value;
            }

            return GetDefaultMessage();
        }

        /// <summary>
        /// Verifica si es un error especial estructurado y devuelve el mensaje real si aplica.
        /// </summary>
        private bool IsStructuredError(string message, out string? result)
        {
            result = null;

            if (!message.TrimStart().StartsWith("{"))
                return false;

            try
            {
                JsonNode? root = JsonNode.Parse(message);
                var code = root?["error"]?["code"]?.GetValue<int>();
                if (code == -1116 || code == -1)
                {
                    result = root?["error"]?["message"]?["value"]?.GetValue<string>();
                    return true;
                }
            }
            catch
            {
                // No estructurado
            }

            return false;
        }

        /// <summary>
        /// Devuelve el mensaje por defecto definido en el archivo JSON o un valor genérico si no está.
        /// </summary>
        public string GetDefaultMessage()
        {
            return _errorMessages.GetValueOrDefault("default", "Error desconocido.");
        }
    }
}