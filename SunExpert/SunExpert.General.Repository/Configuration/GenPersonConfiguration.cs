using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenPersonConfiguration : EntityTypeConfiguration<GenPerson>
    {
        public GenPersonConfiguration() : this("dbo") { }
        public GenPersonConfiguration(string schema)
        {
            ToTable("GenPerson", schema);
            HasKey(x => x.PrsID);
            Property(x => x.PrsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //HasRequired(b => b.MenuDaily)
            //      .WithMany(a => a.MenuDailyDetails)
            //      .HasForeignKey<int>(b => b.MndID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenPerson_I")
                .Parameter(p => p.PrsDocumentNumber, "PrsDocumentNumber")
                .Parameter(p => p.NatID, "NatID")
                .Parameter(p => p.TypePersonDocument, "TypePersonDocument")
                .Parameter(p => p.TypePerson, "TypePerson")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            .Update(u =>
                u.HasName("dbo.GenPerson_U")
                .Parameter(p => p.PrsID, "PrsID")
                .Parameter(p => p.PrsDocumentNumber, "PrsDocumentNumber")
               .Parameter(p => p.NatID, "NatID")
                .Parameter(p => p.TypePersonDocument, "TypePersonDocument")
                .Parameter(p => p.TypePerson, "TypePerson")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
