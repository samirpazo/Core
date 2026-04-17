using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnConfigSegurityEquipmentConfiguration : EntityTypeConfiguration<HmnConfigSegurityEquipment>
    {
        public HmnConfigSegurityEquipmentConfiguration() : this("dbo")
        {

        }

        public HmnConfigSegurityEquipmentConfiguration(string schema)
        {
            ToTable("HmnConfigSegurityEquipment", schema);
            HasKey(x => x.CseID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnConfigSegurityEquipment_I"))
                .Update(u => u.HasName("dbo.HmnConfigSegurityEquipment_U"))
            );
        }
    }
}
