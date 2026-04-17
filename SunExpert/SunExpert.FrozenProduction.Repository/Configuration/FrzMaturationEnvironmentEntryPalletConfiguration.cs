using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzMaturationEnvironmentEntryPalletConfiguration : EntityTypeConfiguration<FrzMaturationEnvironmentEntryPallet>
    {
        public FrzMaturationEnvironmentEntryPalletConfiguration() : this("dbo") { }


        public FrzMaturationEnvironmentEntryPalletConfiguration(string schema)
        {
            ToTable("FrzMaturationAmbientPallet", schema);
            HasKey(x => x.MapID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzMaturationEnvironmentPallet_I")
                )

                .Update(u =>
                    u.HasName("FrzMaturationEnvironmentPallet_U")
                )
            );
        }
    }
}
