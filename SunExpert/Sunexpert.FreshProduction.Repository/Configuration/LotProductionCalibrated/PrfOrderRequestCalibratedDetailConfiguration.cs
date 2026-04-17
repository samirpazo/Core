using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfOrderRequestCalibratedDetailConfiguration : EntityTypeConfiguration<PrfOrderRequestCalibratedDetail>
    {
        public PrfOrderRequestCalibratedDetailConfiguration() : this("dbo") { }
        public PrfOrderRequestCalibratedDetailConfiguration(string schema)
        {
            ToTable("PrfOrderRequestCalibratedDetail", schema);
            HasKey(x => x.OrdID);
            HasRequired(b => b.PrfOrderRequestCalibrated).WithMany(a => a.itemsDetails).HasForeignKey(b => b.OrcID);

            MapToStoredProcedures(
                   x => x.Insert(i => i.HasName("PrfOrderRequestCalibratedDetail_I")
            ).Update(u => u.HasName("PrfOrderRequestCalibratedDetail_U"))
            );
        }
    }
}
