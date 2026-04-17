using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenPersonTelephoneConfiguration : EntityTypeConfiguration<GenPersonTelephone>
    {
        public GenPersonTelephoneConfiguration() : this("dbo") { }
        public GenPersonTelephoneConfiguration(string schema)
        {
            ToTable("GenPersonTelephone", schema);
            HasKey(x => x.PpnID);
            Property(x => x.PpnID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.GenPerson).WithMany(a => a.Telephones).HasForeignKey<int>(b => b.PrsID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenPersonTelephone_I")
                .Parameter(p => p.PrsID, "PrsID")
                .Parameter(p => p.TypePhone, "TypePhone")
                .Parameter(p => p.PpnNumberPhone, "PpnNumberPhone")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID"))
            .Update(u =>
                u.HasName("dbo.GenPersonTelephone_U")
                .Parameter(p => p.PpnID, "PpnID")
                       .Parameter(p => p.PrsID, "PrsID")
                .Parameter(p => p.TypePhone, "TypePhone")
                .Parameter(p => p.PpnNumberPhone, "PpnNumberPhone")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID"))
                );
        }
    }
}
