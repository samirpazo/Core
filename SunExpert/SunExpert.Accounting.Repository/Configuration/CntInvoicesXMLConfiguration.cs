using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Accounting.Domain.Entity;

namespace SunExpert.Accounting.Repository
{
    public class CntInvoicesXMLConfiguration : EntityTypeConfiguration<CntInvoicesXML>
    {
        public CntInvoicesXMLConfiguration() : this("dbo")
        {

        }

        public CntInvoicesXMLConfiguration(string schema)
        {
            ToTable("CntInvoicesXML", schema);
            HasKey(x => x.VxmID);
            Property(x => x.VxmID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //Ignore(x => x.UsrUpdateID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.CntInvoicesXML_I")
                    .Parameter(p => p.SupCode, "SupCode")
                    .Parameter(p => p.SupName, "SupName")
                    .Parameter(p => p.VxmRuc, "VxmRuc")
                    .Parameter(p => p.VxmSerie, "VxmSerie")
                    .Parameter(p => p.VxmIssueDate, "VxmIssueDate")
                    .Parameter(p => p.VxmDueDate, "VxmDueDate")
                    .Parameter(p => p.VxmCurrency, "VxmCurrency")
                    .Parameter(p => p.VxmPaymentMethod, "VxmPaymentMethod")
                    .Parameter(p => p.VxmCompanyName, "VxmCompanyName ")
                    .Parameter(p => p.VxmRucCompany, "VxmRucCompany ")
                    .Parameter(p => p.VxmLegend, "VxmLegend")
                    .Parameter(p => p.VxmSubTotal, "VxmSubTotal")
                    .Parameter(p => p.VxmIgv, "VxmIgv")
                    .Parameter(p => p.VxmTotal, "VxmTotal")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
                .Update(u => u.HasName("dbo.CntInvoicesXML_U")
                    .Parameter(p => p.VxmID, "VxmID")
                    .Parameter(p => p.SupCode, "SupCode")
                    .Parameter(p => p.SupName, "SupName")
                    .Parameter(p => p.VxmRuc, "VxmRuc")
                    .Parameter(p => p.VxmSerie, "VxmSerie")
                    .Parameter(p => p.VxmIssueDate, "VxmIssueDate")
                    .Parameter(p => p.VxmDueDate, "VxmDueDate")
                    .Parameter(p => p.VxmCurrency, "VxmCurrency")
                    .Parameter(p => p.VxmPaymentMethod, "VxmPaymentMethod")
                    .Parameter(p => p.VxmCompanyName, "VxmCompanyName ")
                    .Parameter(p => p.VxmRucCompany, "VxmRucCompany ")
                    .Parameter(p => p.VxmLegend, "VxmLegend")
                    .Parameter(p => p.VxmSubTotal, "VxmSubTotal")
                    .Parameter(p => p.VxmIgv, "VxmIgv")
                    .Parameter(p => p.VxmTotal, "VxmTotal")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );
        }
    }
}
