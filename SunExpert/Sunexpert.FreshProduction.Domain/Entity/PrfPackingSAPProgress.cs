using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    /// <summary>
    /// Entidad para rastrear el progreso de operaciones SAP Service Layer
    /// Permite idempotencia y reintentos seguros en caso de interrupciones
    /// </summary>
    public class PrfPackingSAPProgress
    {
        public int PspID { get; set; }                    // Primary Key
        public string PltID { get; set; }                 // Pallet ID (UNIQUE)
        public int UwoOrderProductionID { get; set; }     // Order Production ID
        
        // Estado de cada operación
        // Estado de cada operación
        public int? PspProductionOrderAbsEntry { get; set; } // AbsoluteEntry de la orden creada
        public bool PspIsProductionOrderCreated { get; set; }
        public bool PspIsProductionOrderReleased { get; set; }
        
        public int? PspInventoryExitDocEntry { get; set; }   // DocEntry de salida
        public bool PspIsInventoryExitCreated { get; set; }
        
        public int? PspInventoryEntryDocEntry { get; set; }  // DocEntry de entrada
        public bool PspIsInventoryEntryCreated { get; set; }
        
        public bool PspIsBaseOrderUpdated { get; set; }
        public bool PspIsLocalDBUpdated { get; set; }
        
        // Control de Concurrencia
        public byte? PspProcessingStatus { get; set; }      // "IDLE", "PROCESSING", "COMPLETED", "FAILED"
        public byte PspStatus { get; set; }              // 1 = Active (Pending), 0 = Inactive (Completed)
        public DateTime? PspProcessingStartTime { get; set; }
        public string PspProcessingUserID { get; set; }      // Usuario que está procesando
        
        // Metadata para debugging
        public string PspLastError { get; set; }
        public int PspRetryCount { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? UsrUpdate { get; set; }
    }
}
