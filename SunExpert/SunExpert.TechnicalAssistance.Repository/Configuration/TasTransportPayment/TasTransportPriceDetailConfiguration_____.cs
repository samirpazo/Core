using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasTransportPriceDetailConfiguration : EntityTypeConfiguration<TasTransportPriceDetail>
    {
        public TasTransportPriceDetailConfiguration() : this("dbo") { }

        public TasTransportPriceDetailConfiguration(string schema)
        {
            //ToTable("TasTransportPriceDetail", schema);
            //HasKey(x => x.TrdID);
            //HasRequired(b => b.TasTransportPrice).WithMany(a => a.items).HasForeignKey(b => b.TrpID);

            //MapToStoredProcedures(x =>
            //   x.Insert(i =>
            //       i.HasName("dbo.TasTransportPriceDetail_I")
            //   ).Update(u =>
            //       u.HasName("dbo.TasTransportPriceDetail_U")
            //   ));

        }
    }
}
