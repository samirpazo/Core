using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public class HmnBiometricEquipmentConfiguration : EntityTypeConfiguration<HmnBiometricEquipment>
    {
        public HmnBiometricEquipmentConfiguration() : this("dbo") { }

        public HmnBiometricEquipmentConfiguration(string schema)
        {
            ToTable("HmnBiometricEquipment", schema);
            HasKey(x => x.BieID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("HmnBiometricEquipment_I"))
                .Update(u => u.HasName("HmnBiometricEquipment_U"))
                );
        }
    }
}
