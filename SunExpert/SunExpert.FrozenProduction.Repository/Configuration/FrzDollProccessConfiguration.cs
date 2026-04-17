using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzDollProccessConfiguration : EntityTypeConfiguration<FrzDollProccess>
    {
        public FrzDollProccessConfiguration() : this("dbo") { }

        public FrzDollProccessConfiguration(string schema)
        {
            ToTable("FrzDollProccess", schema);
            HasKey(x => x.DlpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzDollProccess_I")
                 )

                .Update(u =>
                    u.HasName("FrzDollProccess_U")
                )

            );
        }
    }
}
