using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    public sealed class PrfPrintLabelConfiguration : EntityTypeConfiguration<PrfPrintLabel>
    {
        public PrfPrintLabelConfiguration() : this("dbo") { }
        public PrfPrintLabelConfiguration(string schema)
        {
            ToTable("dbo.PrfPrintLabel", schema);
            HasKey(x => x.PrlID);
            Property(x => x.PrlID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x => x.Insert(i => i.HasName("PrfPrintLabel_I")
            .Parameter(p => p.SppID, "SppID")
            .Parameter(P => P.TrnID, "TrnID")
            .Parameter(P => P.WkrID, "WkrID")
            .Parameter(p => p.PrlStatus, "PrlStatus")
            .Parameter(p => p.SecStatus, "SecStatus")
            .Parameter(p => p.UsrCreateID, "UsrCreateID")
            .Parameter(p => p.SecCreate, "SecCreate")
            .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            .Parameter(p => p.SecUpdate, "SecUpdate")
            )

            .Update(u => u.HasName("Update"))
            );
        }
    }
}
