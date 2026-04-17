using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzMaturationChamberEntryPalletConfiguration : EntityTypeConfiguration<FrzMaturationChamberEntryPallet>
    {
        public FrzMaturationChamberEntryPalletConfiguration() : this("dbo") { }


        public FrzMaturationChamberEntryPalletConfiguration(string schema)
        {
            ToTable("FrzMaturationChamberPallet", schema);
            HasKey(x => x.McpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzMaturationChamberPallet_I")
                )

                .Update(u =>
                    u.HasName("FrzMaturationChamberPallet_U")
                )
            );
        }
    }
}
