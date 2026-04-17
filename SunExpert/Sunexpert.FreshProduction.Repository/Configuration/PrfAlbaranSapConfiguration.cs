using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    public sealed class PrfAlbaranSapConfiguration : EntityTypeConfiguration<PrfAlbaranSap>
    {
        public PrfAlbaranSapConfiguration() : this("dbo") { }
        public PrfAlbaranSapConfiguration(string schema)
        {
            ToTable("PrfAlbaranSap", schema);
            HasKey(x => x.AlsID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfAlbaranSap_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfAlbaranSap_U")
                )
            );
        }
    }
}
