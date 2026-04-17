using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class PrfAlbaranConfiguration : EntityTypeConfiguration<PrfAlbaran>
    {

        public PrfAlbaranConfiguration() : this("dbo") { }
        public PrfAlbaranConfiguration(string schema)
        {
            ToTable("PrfAlbaran", schema);
            HasKey(x => x.AlbID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfAlbaran_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfAlbaran_U")
                )
            );
        }
    }
}
