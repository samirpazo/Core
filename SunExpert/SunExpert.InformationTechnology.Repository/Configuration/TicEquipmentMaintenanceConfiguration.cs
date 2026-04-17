using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentMaintenanceConfiguration : EntityTypeConfiguration<TicEquipmentMaintenance>
    {
        public TicEquipmentMaintenanceConfiguration() : this("dbo") { }

        public TicEquipmentMaintenanceConfiguration(string schema)
        {
            ToTable("TicEquipmentMaintenance", schema);
            HasKey(x => x.TemID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicEquipmentMaintenance_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicEquipmentMaintenance_U")
                )
            );
        }
    }
}
