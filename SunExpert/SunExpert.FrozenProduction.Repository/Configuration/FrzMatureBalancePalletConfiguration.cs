using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzMatureBalancePalletConfiguration : EntityTypeConfiguration<FrzMatureBalancePallet>
    {
        public FrzMatureBalancePalletConfiguration() : this("dbo") { }

        public FrzMatureBalancePalletConfiguration(string schema)
        {
            ToTable("FrzMatureBalancePallet");
            HasKey(x => x.MbpID);
            Property(x => x.MbpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.MbpDate);
            Ignore(x => x.LlpOrigin);
            Ignore(x => x.LpsID);
            Ignore(x => x.LpsHistory);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzMatureBalancePallet_I")
                )
            );
        }
    }
}
