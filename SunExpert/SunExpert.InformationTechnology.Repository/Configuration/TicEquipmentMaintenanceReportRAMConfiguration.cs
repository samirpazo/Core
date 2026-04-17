using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentMaintenanceReportRAMConfiguration : EntityTypeConfiguration<TicEquipmentMaintenanceReportRAM>
    {
        public TicEquipmentMaintenanceReportRAMConfiguration() : this("dbo") { }

        public TicEquipmentMaintenanceReportRAMConfiguration(string schema)
        {
            ToTable("TicEquipmentMaintenanceReportRAM", schema);
            HasKey(x => x.RamID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicEquipmentMaintenanceReportRAM_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicEquipmentMaintenanceReportRAM_U")
                )
            );
        }
    }
}
