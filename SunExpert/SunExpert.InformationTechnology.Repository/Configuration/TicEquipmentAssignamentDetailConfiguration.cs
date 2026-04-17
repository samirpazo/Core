using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    public sealed class TicEquipmentAssignamentDetailConfiguration : EntityTypeConfiguration<TicEquipmentAssignamentDetail>
    {

        public TicEquipmentAssignamentDetailConfiguration() : this("dbo") { }

        public TicEquipmentAssignamentDetailConfiguration(string schema)
        {
            ToTable("TicEquipmentAssignamentDetail");
            HasKey(x => x.AsdID);

            HasRequired(b => b.TicEquipmentAssignament).WithMany(a => a.TicEquipmentAssignamentDetails).HasForeignKey(b => b.AsgID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("TicEquipmentAssignamentDetail_I")
                )

                .Update(u =>
                    u.HasName("TicEquipmentAssignamentDetail_U")
                )
            );
        }

    }
}
