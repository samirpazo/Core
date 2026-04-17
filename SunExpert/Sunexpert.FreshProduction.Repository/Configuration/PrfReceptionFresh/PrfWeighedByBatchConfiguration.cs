using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfWeighedByBatchConfiguration : EntityTypeConfiguration<PrfWeighedByBatch>
    {
        public PrfWeighedByBatchConfiguration() : this("dbo") { }

        public PrfWeighedByBatchConfiguration(string schema)
        {
            ToTable("PrfWeighedBatch", schema);
            HasKey(x => x.WpbID);
            //Property(x => x.WpbWeightGross).HasPrecision(4, 4);
            //Property(x => x.WpbWeightNet).HasPrecision(4, 4);
            //Property(x => x.WpbWeightAverageJaba).HasPrecision(4, 4);

            MapToStoredProcedures(x =>
                 x.Insert(i =>
                     i.HasName("PrfWeighedByBatch_I")
                 ).Update(u =>
                     u.HasName("PrfWeighedByBatch_U")
                 )

             );
        }
    }
}
