using SunExpert.InformationTechnology.Domain.Entity;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentRentalConfiguration : EntityTypeConfiguration<TicEquipmentRental>
    {

        public TicEquipmentRentalConfiguration() : this("dbo") { }

        public TicEquipmentRentalConfiguration(string schema)
        {
            ToTable("EquipmentRentals", schema);
            HasKey(x => x.ErID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.EquipmentRentals_I"))
                .Update(u => u.HasName("dbo.EquipmentRentals_U"))
            );
        }

    }
}
