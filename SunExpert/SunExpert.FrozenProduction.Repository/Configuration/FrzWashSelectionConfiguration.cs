using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzWashSelectionConfiguration : EntityTypeConfiguration<FrzWashSelection>
    {

        public FrzWashSelectionConfiguration() : this("dbo") { }

        public FrzWashSelectionConfiguration(string schema)
        {
            ToTable("FrzWashSelection");
            HasKey(x => x.WssID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("FrzWashSelection_I"))
                .Update(u => u.HasName("FrzWashSelection_U"))
            );
        }

    }
}
