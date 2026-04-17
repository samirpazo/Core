using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentMaintenanceDetailConfiguration : EntityTypeConfiguration<TicEquipmentMaintenanceDetail>
    {
        public TicEquipmentMaintenanceDetailConfiguration() : this("dbo") { }
        public TicEquipmentMaintenanceDetailConfiguration(string schema)
        {
            ToTable("TicEquipmentMaintenanceDetail", schema);
            HasKey(x => x.EmdID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicEquipmentMaintenanceDetail_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicEquipmentMaintenanceDetail_U")
                )
            );
        }
    }
}
