using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentMaintenanceReportConfiguration : EntityTypeConfiguration<TicEquipmentMaintenanceReport>
    {
        public TicEquipmentMaintenanceReportConfiguration() : this("dbo") { }

        public TicEquipmentMaintenanceReportConfiguration(string schema)
        {
            ToTable("TicEquipmentMaintenanceReport", schema);
            HasKey(x => x.RptID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicEquipmentMaintenanceReport_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicEquipmentMaintenanceReport_U")
                )
            );
        }
    }
}
