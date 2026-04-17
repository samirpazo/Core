using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    public sealed class TicEquipmentAssignamentConfiguration : EntityTypeConfiguration<TicEquipmentAssignament>
    {
        public TicEquipmentAssignamentConfiguration() : this("dbo") { }

        public TicEquipmentAssignamentConfiguration(string schema)
        {
            ToTable("TicEquipmentAssignament", schema);
            HasKey(x => x.AsgID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("TicEquipmentAssignament_I")
                )

                .Update(u =>
                    u.HasName("TicEquipmentAssignament_U")
                )
            );
        }
    }
}
