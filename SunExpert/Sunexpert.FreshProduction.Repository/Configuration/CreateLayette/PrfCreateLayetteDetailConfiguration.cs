using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfCreateLayetteDetailConfiguration : EntityTypeConfiguration<PrfCreateLayetteDetail>
    {
        public PrfCreateLayetteDetailConfiguration() : this("dbo") { }
        public PrfCreateLayetteDetailConfiguration(string schema)
        {
            ToTable("PrfCreateLayetteDetail", schema);
            HasKey(x => x.CldID);
            Property(x => x.CldID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.CreateLayette).WithMany(a => a.CreateLayetteDetail).HasForeignKey(b => b.LayID);

            //Ignore(x => x.SecUpdate);
            //Ignore(x => x.UsrUpdateID);

            //HasMany(e => e.).WithRequired(e => e.);
            //HasRequired(b => b.CreateLayette).WithMany(a => a.CreateLayetteDetail).HasForeignKey(b => b.LayID);

            MapToStoredProcedures(x => x.Insert(i => i.HasName("PrfCreateLayetteDetail_I")
            .Parameter(p => p.LayID, "LayID")
            .Parameter(p => p.RcfID, "RcfID")
            .Parameter(p => p.TypeCaliber, "TypeCaliber")
            .Parameter(p => p.TypeDestiny, "TypeDestiny")
            .Parameter(p => p.TypeCultive, "TypeCultive")
            .Parameter(p => p.TypeCrop, "TypeCrop")
            .Parameter(p => p.VrtID, "VrtID")
            .Parameter(p => p.LppQuantityJaba, "LppQuantityJaba")
            .Parameter(p => p.CldStatus, "CldStatus")
            .Parameter(p => p.SecStatus, "SecStatus")
            .Parameter(p => p.UsrCreateID, "UsrCreateID")
            .Parameter(p => p.SecCreate, "SecCreate")
            .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            .Parameter(p => p.SecUpdate, "SecUpdate")
            )
            .Update(u => u.HasName("PrfCreateLayetteDetail_U")
            .Parameter(p => p.CldID, "CldID")
            .Parameter(p => p.LayID, "LayID")
            .Parameter(p => p.RcfID, "RcfID")
            .Parameter(p => p.TypeCaliber, "TypeCaliber")
            .Parameter(p => p.TypeDestiny, "TypeDestiny")
            .Parameter(p => p.TypeCultive, "TypeCultive")
            .Parameter(p => p.TypeCrop, "TypeCrop")
            .Parameter(p => p.VrtID, "VrtID")
            .Parameter(p => p.LppQuantityJaba, "LppQuantityJaba")
            .Parameter(p => p.CldStatus, "CldStatus")
            .Parameter(p => p.SecStatus, "SecStatus")
            .Parameter(p => p.UsrCreateID, "UsrCreateID")
            .Parameter(p => p.SecCreate, "SecCreate")
            .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            .Parameter(p => p.SecUpdate, "SecUpdate")
            )

            );
        }
    }
}
