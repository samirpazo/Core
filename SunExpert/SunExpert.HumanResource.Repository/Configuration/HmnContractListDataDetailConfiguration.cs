using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    internal sealed class HmnContractListDataDetailConfiguration : EntityTypeConfiguration<HmnContractListDataDetail>
    {
        public HmnContractListDataDetailConfiguration() : this("dbo") { }
        public HmnContractListDataDetailConfiguration(string schema)
        {
            ToTable("HmnAgreementCertificatedDetail", schema);
            HasKey(x => x.AcdID);
            Property(x => x.AcdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(x => x.certificate)
                .WithMany(i => i.Detail)
                .HasForeignKey(x => x.AgcID);


            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnContractListDetail_I")
                    .Parameter(p => p.AgcID, "AgcID")
                    .Parameter(p => p.AmsID, "AmsID")
                    .Parameter(p => p.AgtID, "AgtID")
                    .Parameter(p => p.PrsDocumentNumber, "PrsDocumentNumber")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
                .Update(u => u.HasName("dbo.HmnContractListDetail_U")
                    .Parameter(p => p.AgcID, "AgcID")
                    .Parameter(p => p.AmsID, "AmsID")
                    .Parameter(p => p.AgtID, "AgtID")
                    .Parameter(p => p.PrsDocumentNumber, "PrsDocumentNumber")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );
        }
    }
}
