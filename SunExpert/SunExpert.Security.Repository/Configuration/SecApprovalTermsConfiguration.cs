using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecApprovalTermsConfiguration : EntityTypeConfiguration<SecApprovalTerms>
    {
        public SecApprovalTermsConfiguration() : this("dbo") { }
        public SecApprovalTermsConfiguration(string schema)
        {
            ToTable("SecApprovalTerms", schema);
            HasKey(x => x.AtmID);
            Property(x => x.AtmID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecApprovalTerms_I")
                .Parameter(p => p.AccID, "AccID")
                .Parameter(p => p.TypeTerms, "TypeTerms")
                .Parameter(p => p.TypeOperator, "TypeOperator")
                .Parameter(p => p.AtmCondition, "AtmCondition")
                .Parameter(p => p.AtmValue, "AtmValue")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.SecApprovalTerms_U")
                .Parameter(p => p.AtmID, "AtmID")
                .Parameter(p => p.AccID, "AccID")
                .Parameter(p => p.TypeTerms, "TypeTerms")
                .Parameter(p => p.TypeOperator, "TypeOperator")
                .Parameter(p => p.AtmCondition, "AtmCondition")
                .Parameter(p => p.AtmValue, "AtmValue")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
        );
        }
    }
}
