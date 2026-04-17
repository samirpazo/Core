using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfSupplyingDetailConfiguration : EntityTypeConfiguration<PrfSupplyingDetail>
    {
        public PrfSupplyingDetailConfiguration() : this("dbo") { }

        public PrfSupplyingDetailConfiguration(string schema)
        {
            ToTable("PrfSupplyingDetail", schema);
            HasKey(x => x.SpdID);

            //Property(x => x.SpdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //HasRequired(b => b.DataSupplying).WithMany(a => a.DataSupplyingDetail).HasForeignKey(b => b.SppID);
            //Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                 x.Insert(i =>
                     i.HasName("dbo.PrfSupplyingDetail_I")

                 ).Update(u =>
                     u.HasName("dbo.PrfSupplyingDetail_U")
                 )
             );
        }
    }
}
