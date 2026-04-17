using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzTemperatureHoursEthyleneConfiguration : EntityTypeConfiguration<FrzTemperatureHoursEthylene>
    {
        public FrzTemperatureHoursEthyleneConfiguration() : this("dbo")
        {

        }

        public FrzTemperatureHoursEthyleneConfiguration(string schema)
        {
            ToTable("FrzTemperatureHoursEthylene", schema);
            HasKey(x => x.TehID);
            //Property(x => x.TehID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);        


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzTemperatureHoursEthylene_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzTemperatureHoursEthylene_U")
                )

            );
        }
    }
}
