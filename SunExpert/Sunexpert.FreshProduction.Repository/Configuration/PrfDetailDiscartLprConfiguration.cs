using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfDetailDiscartLprConfiguration : EntityTypeConfiguration<PrfDetailaDiscartLpr>
    {
        public PrfDetailDiscartLprConfiguration() : this("dbo") { }
        public PrfDetailDiscartLprConfiguration(string schema)
        {
            ToTable("PrfDetailDiscartLprConfiguration", schema);
            HasKey(x => x.DetDisID);
            Property(x => x.DetDisID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            // HasRequired(b => b.LotProductionDiscart).WithMany(a => a.DetailDiscart).HasForeignKey(b => b.DisLprID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfDetailDiscartLpr_I")
                    .Parameter(p => p.DisLprID, "DisLprID")
                    .Parameter(p => p.DetDisName, "DetDisName")
                    .Parameter(p => p.DetPercentage, "DetPercentage")
                    .Parameter(P => P.DetQuantity, "DetQuantity")
                    .Parameter(p => p.SecStatus, "SecStatus")
                 )
            .Update(u =>
                    u.HasName("dbo.PrfDetailDiscartLpr_U")
                    .Parameter(p => p.DetDisID, "DetDisID")
                    .Parameter(p => p.DisLprID, "DisLprID")
                    .Parameter(p => p.DetDisName, "DetDisName")
                    .Parameter(p => p.DetPercentage, "DetPercentage")
                    .Parameter(P => P.DetQuantity, "DetQuantity")
                    .Parameter(p => p.SecStatus, "SecStatus")
                )
            );
        }
    }
}


