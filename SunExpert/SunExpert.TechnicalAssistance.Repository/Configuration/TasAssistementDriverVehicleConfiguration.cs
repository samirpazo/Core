using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public class TasAssistementDriverVehicleConfiguration : EntityTypeConfiguration<TasAssistementDriverVehicle>
    {
        public TasAssistementDriverVehicleConfiguration() : this("dbo") { }
        public TasAssistementDriverVehicleConfiguration(string schema)
        {
            ToTable("TasAssistementDriverVehicle", schema);
            HasKey(x => x.AdvID);
            Property(x => x.AdvID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasAssistementDriverVehicle_I")
                 ).Update(u =>
                u.HasName("dbo.TasAssistementDriverVehicle_U")
               ));

        }
    }
}
