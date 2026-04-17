using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfWeighedParamConfigConfiguration : EntityTypeConfiguration<PrfWeighedParamConfig>
    {
        public PrfWeighedParamConfigConfiguration() : this("dbo") { }

        public PrfWeighedParamConfigConfiguration(string schema)
        {
            ToTable("PrfWeighedParamConfig", schema);
            HasKey(x => x.WpcID);

            MapToStoredProcedures(x =>
                 x.Insert(i =>
                     i.HasName("PrfWeighedParamConfig_I")
                 ).Update(u =>
                     u.HasName("PrfWeighedParamConfig_U")
                 )

             );
        }
    }
}
