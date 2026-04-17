using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenNaturalPersonConfiguration : EntityTypeConfiguration<GenNaturalPerson>
    {
        public GenNaturalPersonConfiguration() : this("dbo") { }
        public GenNaturalPersonConfiguration(string schema)
        {
            ToTable("GenNaturalPerson", schema);
            HasKey(x => x.NtpID);
            Property(x => x.NtpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            // HasRequired(b => b.GenPerson). .HasForeignKey<int>(b => b.PrsID);
            //HasMany(e => e.GenNaturalPersonDriver).WithRequired(e => e.);
            //HasRequired(e => e.GenNaturalPersonDriver).has(e => e.GenNaturalPerson);
            HasRequired(q => q.GenPerson)
                   .WithMany().HasForeignKey(x => x.PrsID);

            HasMany(q => q.GenNaturalPersonDriver).WithRequired(x => x.GenNaturalPerson).HasForeignKey(x => x.NtpID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenNaturalPerson_I")
                .Parameter(p => p.PrsID, "PrsID")
                .Parameter(p => p.NtpPaternalSurname, "NtpPaternalSurname")
                .Parameter(p => p.NtpMaternalSurname, "NtpMaternalSurname")
                .Parameter(p => p.NtpName, "NtpName")
                .Parameter(p => p.NtpBirthDate, "NtpBirthDate")
                .Parameter(p => p.TypeSex, "TypeSex")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenNaturalPerson_U")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.PrsID, "PrsID")
                .Parameter(p => p.NtpPaternalSurname, "NtpPaternalSurname")
                .Parameter(p => p.NtpMaternalSurname, "NtpMaternalSurname")
                .Parameter(p => p.NtpName, "NtpName")
                .Parameter(p => p.NtpBirthDate, "NtpBirthDate")
                .Parameter(p => p.TypeSex, "TypeSex")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
