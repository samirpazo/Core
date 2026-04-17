using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository
{
    internal sealed class GenPersonEmailConfiguration : EntityTypeConfiguration<GenPersonEmail>
    {
        public GenPersonEmailConfiguration() : this("dbo") { }
        public GenPersonEmailConfiguration(string schema)
        {
            ToTable("GenPersonEmail", schema);
            HasKey(x => x.PemID);
            Property(x => x.PemID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(b => b.GenPerson).WithMany(x => x.Emails).HasForeignKey<int>(x => x.PrsID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenPersonEmail_I")
                .Parameter(p => p.PrsID, "PrsID")
                .Parameter(p => p.PemEmail, "PemEmail")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.PemIsDefault, "PemIsDefault")
                .Parameter(p => p.TypeDomainEmail, "TypeDomainEmail")
                )
            .Update(u =>
                u.HasName("dbo.GenPersonEmail_U")
                .Parameter(p => p.PemID, "PemID")
                .Parameter(p => p.PrsID, "PrsID")
                .Parameter(p => p.PemEmail, "PemEmail")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.PemIsDefault, "PemIsDefault")
                .Parameter(p => p.TypeDomainEmail, "TypeDomainEmail"))
                );
        }
    }
}
