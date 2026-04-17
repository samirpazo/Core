using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfBrixColorDetailConfiguration : EntityTypeConfiguration<PrfBrixColorDetail>
    {
        public PrfBrixColorDetailConfiguration() : this("dbo") { }

        public PrfBrixColorDetailConfiguration(string schema)
        {
            ToTable("PrfBrixColorDetail", schema);
            HasKey(x => x.BcdID);
            Property(x => x.BcdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //HasRequired(b => b.DataBrix).WithMany(a => a.DataBrixColorDetail).HasForeignKey(b => b.BrxID);

            //Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            //MapToStoredProcedures(x =>
            //    x.Insert(i =>
            //        i.HasName("dbo.PrfBrixColorDetail_I")

            //            //.Parameter(p => p.BcdID, "BcdID")
            //            .Parameter(p => p.BrxID, "BrxID")
            //            .Parameter(p => p.BxcID, "BxcID")
            //            .Parameter(p => p.TypeCaliber, "TypeCaliber")
            //            .Parameter(p => p.BcdStatus, "BcdStatus")
            //            .Parameter(p => p.Secstatus, "Secstatus")
            //            .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            //            .Parameter(p => p.UsrCreateID, "UsrCreateID")
            //        )

            //    .Update(u =>
            //        u.HasName("dbo.PrfBrixColorDetail_U")   
            //            .Parameter(p => p.BcdID, "BcdID")
            //            .Parameter(p => p.BrxID, "BrxID")
            //            .Parameter(p => p.BxcID, "BxcID")
            //            .Parameter(p => p.TypeCaliber, "TypeCaliber")
            //            .Parameter(p => p.BcdStatus, "BcdStatus")
            //            .Parameter(p => p.Secstatus, "Secstatus")
            //            .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            //            .Parameter(p => p.UsrCreateID, "UsrCreateID")
            //    )
            //);
        }
    }
}
