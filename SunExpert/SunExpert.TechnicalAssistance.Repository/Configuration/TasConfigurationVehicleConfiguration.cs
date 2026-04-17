using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasConfigurationVehicleConfiguration : EntityTypeConfiguration<TasConfigurationVehicle>
    {
        public TasConfigurationVehicleConfiguration() : this("dbo") { }
        public TasConfigurationVehicleConfiguration(string schema)
        {
            ToTable("TasConfigurationVehicle", schema);
            HasKey(x => x.CfvID);
            Property(x => x.CfvID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.TasConfigurationVehicle_I")
            ).Update(u => u.HasName("dbo.TasConfigurationVehicle_U")));
        }
    }
}
