using System;
using System.Collections.Generic;

namespace SunExpert.DniSignerHost.Class
{
    public class BatchSignRequest
    {
        public string Dni { get; set; }
        public List<BatchFileItem> Files { get; set; }
    }

    public class BatchFileItem
    {
        public string FilePath { get; set; }
        public SignatureCoordinate SignatureConfig { get; set; }
        public bool Visible { get; set; } = true;
    }

    public class BatchSignResponse
    {
        public int TotalFiles { get; set; }
        public int SignedCount { get; set; }
        public int ErrorCount { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }

    public class SignatureCircuit
    {
        public string CircuitId { get; set; }
        public string FolderPath { get; set; }
        public List<CircuitSigner> Signers { get; set; }
        public int CurrentStep { get; set; }
        public string Status { get; set; } // "Pending", "InProgress", "Completed"
    }

    public class CircuitSigner
    {
        public int Order { get; set; }
        public string UserId { get; set; } // ID de usuario del sistema (para notificaciones)
        public string Dni { get; set; }
        public string FullName { get; set; }
        public string Status { get; set; } // "Pending", "Signed"
        public SignatureCoordinate SignatureConfig { get; set; } // Configuración por defecto para este firmante
    }
}
