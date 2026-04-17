using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenNumerationDocumentConfiguration : EntityTypeConfiguration<GenNumerationDocument>
    {
        public GenNumerationDocumentConfiguration() : this("dbo") { }
        public GenNumerationDocumentConfiguration(string schema)
        {
            ToTable("GenNumerationDocument", schema);
            HasKey(x => x.NudID);
            Property(x => x.NudID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenNumerationDocument_I")
                .Parameter(p => p.TypeDocument, "TypeDocument")
                .Parameter(p => p.NudSerie, "NudSerie")
                .Parameter(p => p.NudCorrelative, "NudCorrelative")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.GenNumerationDocument_U")
                .Parameter(p => p.NudID, "NudID")
                .Parameter(p => p.TypeDocument, "TypeDocument")
                .Parameter(p => p.NudSerie, "NudSerie")
                .Parameter(p => p.NudCorrelative, "NudCorrelative")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")

            )
        );
        }
    }
}
