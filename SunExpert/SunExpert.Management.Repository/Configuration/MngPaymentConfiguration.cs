using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain.Entity;

namespace SunExpert.Management.Repository.Configuration
{
    internal sealed class MngPaymentConfiguration : EntityTypeConfiguration<MngPayment>
    {
        public MngPaymentConfiguration() : this("dbo") { }
        public MngPaymentConfiguration(string schema)
        {
            ToTable("MngPayment", schema);
            HasKey(x => x.PmtID);
            Property(x => x.PmtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            //HasRequired(b => b.SuperviceForemen).WithMany(a => a.DetailSuperviceForeman).HasForeignKey(b => b.AsfID);

            MapToStoredProcedures(x =>
            x.Insert(i => i.HasName("MngPayment_I")
            .Parameter(p => p.PmtFile, "DttFile")
            .Parameter(p => p.DocNum, "DocNum")
            .Parameter(p => p.PmtParameter, "DttParameter")
            .Parameter(p => p.PmtMessage, "DttMessage")
            .Parameter(p => p.UsrCreateID, "UsrCreateID")
            )
            );
        }
    }
}
