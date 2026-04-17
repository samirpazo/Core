using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfOrderRequestCalibratedConfiguration : EntityTypeConfiguration<PrfOrderRequestCalibrated>
    {
        public PrfOrderRequestCalibratedConfiguration() : this("dbo") { }
        public PrfOrderRequestCalibratedConfiguration(string schema)
        {
            ToTable("PrfOrderRequestCalibrated", schema);
            HasKey(x => x.OrcID);

            MapToStoredProcedures(
                   x => x.Insert(i => i.HasName("PrfOrderRequestCalibrated_I")
            ).Update(u => u.HasName("PrfOrderRequestCalibrated_U"))
            );
        }
    }
}
