using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentMaintenanceDetailReprogramConfiguration : EntityTypeConfiguration<TicEquipmentMaintenanceDetailReprogram>
    {
        public TicEquipmentMaintenanceDetailReprogramConfiguration() : this("dbo") { }
        public TicEquipmentMaintenanceDetailReprogramConfiguration(string schema)
        {
            ToTable("TicEquipmentMaintenanceDetailReprogram", schema);
            HasKey(x => x.MdrID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicEquipmentMaintenanceDetailReprogram_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicEquipmentMaintenanceDetailReprogram_U")
                )
            );
        }
    }
}
