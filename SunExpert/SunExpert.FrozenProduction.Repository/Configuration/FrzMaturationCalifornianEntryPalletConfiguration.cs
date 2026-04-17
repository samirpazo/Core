using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzMaturationCalifornianEntryPalletConfiguration : EntityTypeConfiguration<FrzMaturationCalifornianEntryPallet>
    {
        public FrzMaturationCalifornianEntryPalletConfiguration() : this("dbo") { }

        public FrzMaturationCalifornianEntryPalletConfiguration(string schema)
        {
            ToTable("FrzMaturationCalifornianPallet", schema);
            HasKey(x => x.McpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzMaturationCalifornianPallet_I")
                )

                .Update(u =>
                    u.HasName("FrzMaturationCalifornianPallet_U")
                )
            );
        }
    }
}
