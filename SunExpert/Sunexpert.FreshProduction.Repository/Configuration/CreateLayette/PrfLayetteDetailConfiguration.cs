using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    public sealed class PrfLayetteDetailConfiguration : EntityTypeConfiguration<PrfLayetteDetail>
    {
        public PrfLayetteDetailConfiguration() : this("dbo") { }

        public PrfLayetteDetailConfiguration(string schema)
        {
            ToTable("PrfLayetteDetail", schema);
            HasKey(x => x.LydID);
            HasRequired(b => b.PrfLayette).WithMany(a => a.itemsDetail).HasForeignKey(b => b.LytID);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfLayetteDetail_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfLayetteDetail_U")
                )
            );

        }
    }
}
