using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzColorByCultiveConfiguration : EntityTypeConfiguration<FrzColorByCultive>
    {

        public FrzColorByCultiveConfiguration() : this("dbo") { }

        public FrzColorByCultiveConfiguration(string schema)
        {
            ToTable("FrzColorByCultive", schema);
            HasKey(x => x.CbcID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzColorByCultive_I")
                )
                .Update(u =>
                    u.HasName("FrzColorByCultive_U")
                )
            );
        }

    }
}
