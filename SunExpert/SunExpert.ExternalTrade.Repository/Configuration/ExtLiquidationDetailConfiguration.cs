using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.Repository
{
    internal sealed class ExtLiquidationDetailConfiguration : EntityTypeConfiguration<ExtLiquidationDetail>
    {
        public ExtLiquidationDetailConfiguration() : this("dbo") { }

        public ExtLiquidationDetailConfiguration(string schema)
        {
            ToTable("ExtLiquidationDetail", schema);
            HasKey(x => x.EldID);
            Property(x => x.EldID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.ExtLiquidation).WithMany(b => b.ExtLiquidationDetail).HasForeignKey(b => b.ExlID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                        i.HasName("dbo.ExtLiquidationDetail_I")
                    )
                .Update(u =>
                        u.HasName("dbo.ExtLiquidationDetail_U")
                    )
            );
        }
    }
}
