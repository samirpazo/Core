using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Accounting.Domain.Entity;

namespace SunExpert.Accounting.Repository
{
    public class CntInvoicesXMLDetailConfiguration : EntityTypeConfiguration<CntInvoicesXMLDetail>
    {
        public CntInvoicesXMLDetailConfiguration() : this("dbo") { }

        public CntInvoicesXMLDetailConfiguration(string schema)
        {
            ToTable("CntInvoicesXMLDetail", schema);
            HasKey(x => x.DxmID);
            Property(x => x.DxmID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(x => x.Invoice)
                .WithMany(i => i.Detail)
                .HasForeignKey(x => x.VxmID);


            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.CntInvoicesXMLDetail_I")
                    .Parameter(p => p.VxmID, "VxmID")
                    .Parameter(p => p.DxmQuantity, "DxmQuantity")
                    .Parameter(p => p.DxmDescription, "DxmDescription")
                    .Parameter(p => p.DxmTax, "DxmTax")
                    .Parameter(p => p.DxmIgvPercentage, "DxmIgvPercentage")
                    .Parameter(p => p.DxmTypeAffectation, "DxmTypeAffectation")
                    .Parameter(p => p.DxmUnitPrice, "DxmUnitPrice")
                    .Parameter(p => p.DxmTotal, "DxmTotal")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                )
                .Update(u => u.HasName("dbo.CntInvoicesXMLDetail_U")
                    .Parameter(p => p.DxmID, "DxmID")
                    .Parameter(p => p.VxmID, "VxmID")
                    .Parameter(p => p.DxmQuantity, "DxmQuantity")
                    .Parameter(p => p.DxmDescription, "DxmDescription")
                    .Parameter(p => p.DxmTax, "DxmTax")
                    .Parameter(p => p.DxmIgvPercentage, "DxmIgvPercentage")
                    .Parameter(p => p.DxmTypeAffectation, "DxmTypeAffectation")
                    .Parameter(p => p.DxmUnitPrice, "DxmUnitPrice")
                    .Parameter(p => p.DxmTotal, "DxmTotal")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                )
            );
        }
    }
}
