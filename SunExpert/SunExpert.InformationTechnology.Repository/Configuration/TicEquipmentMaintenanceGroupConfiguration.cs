using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentMaintenanceGroupConfiguration: EntityTypeConfiguration<TicEquipmentMaintenanceGroup>
    {
        public TicEquipmentMaintenanceGroupConfiguration() : this("dbo") { }

        public TicEquipmentMaintenanceGroupConfiguration(string schema)
        {
            ToTable("TicEquipmentMaintenanceGroup", schema);
            HasKey(x => x.EmgID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicEquipmentMaintenanceGroup_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicEquipmentMaintenanceGroup_U")
                )
            );
        }
    }
}
