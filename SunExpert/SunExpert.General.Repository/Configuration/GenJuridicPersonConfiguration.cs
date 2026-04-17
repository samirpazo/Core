using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenJuridicPersonConfiguration : EntityTypeConfiguration<GenJuridicPerson>
    {
        public GenJuridicPersonConfiguration() : this("dbo") { }
        public GenJuridicPersonConfiguration(string schema)
        {
            ToTable("GenJuridicPerson", schema);
            HasKey(x => x.JrpID);
            Property(x => x.JrpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.GenPerson).WithMany()
               .HasForeignKey<int>(b => b.PrsID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenJuridicPerson_I")
                .Parameter(p => p.JrpName, "JrpName")
                .Parameter(p => p.JrpBusinessName, "JrpBusinessName")
                .Parameter(p => p.PrsID, "PrsID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenJuridicPerson_U")
                .Parameter(p => p.JrpID, "JrpID")
                .Parameter(p => p.PrsID, "PrsID")
                .Parameter(p => p.JrpName, "JrpName")
                .Parameter(p => p.JrpBusinessName, "JrpBusinessName")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
