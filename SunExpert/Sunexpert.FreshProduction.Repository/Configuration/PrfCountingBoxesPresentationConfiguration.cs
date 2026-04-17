using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfCountingBoxesPresentationConfiguration : EntityTypeConfiguration<PrfCountingBoxesPresentation>
    {

        public PrfCountingBoxesPresentationConfiguration() : this("dbo") { }

        public PrfCountingBoxesPresentationConfiguration(string schema)
        {
            ToTable("PrfCountingBoxesPresentation");
            HasKey(x => x.CbpID);
            //Property(x => x.CbpCode).HasMaxLength(24);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfCountingBoxesPresentation_I")

                )

                .Update(u =>
                    u.HasName("dbo.PrfCountingBoxesPresentation_U")
                )
            );
        }

    }
}
