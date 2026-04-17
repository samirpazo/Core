using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfReceptionFreshConfiguration : EntityTypeConfiguration<PrfReceptionFresh>
    {

        public PrfReceptionFreshConfiguration() : this("dbo") { }
        public PrfReceptionFreshConfiguration(string schema)
        {
            ToTable("PrfReceptionFresh", schema);
            HasKey(x => x.RcfID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfReceptionFresh_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfReceptionFresh_U")
                )
            );
        }
    }
}
