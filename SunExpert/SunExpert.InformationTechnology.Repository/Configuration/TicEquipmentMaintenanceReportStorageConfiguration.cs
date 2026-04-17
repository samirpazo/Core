using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentMaintenanceReportStorageConfiguration : EntityTypeConfiguration<TicEquipmentMaintenanceReportStorage>
    {
        public TicEquipmentMaintenanceReportStorageConfiguration() : this("dbo") { }

        public TicEquipmentMaintenanceReportStorageConfiguration(string schema)
        {
            ToTable("TicEquipmentMaintenanceReportStorage", schema);
            HasKey(x => x.RstID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicEquipmentMaintenanceReportStorage_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicEquipmentMaintenanceReportStorage_U")
                )
            );
        }
    }
}
