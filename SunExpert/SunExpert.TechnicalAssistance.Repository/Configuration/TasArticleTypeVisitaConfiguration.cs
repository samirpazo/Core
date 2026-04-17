using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasArticleTypeVisitaConfiguration : EntityTypeConfiguration<TasArticleTypeVisita>
    {
        public TasArticleTypeVisitaConfiguration() : this("dbo") { }

        public TasArticleTypeVisitaConfiguration(string schema)
        {
            ToTable("TasArticleTypeVisitaConfiguration", schema);
            //HasKey(x => x.VrtID);
            // Property(x => x.VrtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasArticleTypeVisita_I")
                //.Parameter(p => p.VrtID, "VrtID")
                .Parameter(p => p.DedValue, "DedValue")
                .Parameter(p => p.ArtID, "ArtID")
                 .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.AtvStatus, "AtvStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                   .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                   )


            .Update(u =>
                u.HasName("dbo.TasArticleTypeVisita_U")
                .Parameter(p => p.AtvID, "AtvID")
                .Parameter(p => p.DedValue, "DedValue")
                .Parameter(p => p.ArtID, "ArtID")
                 .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.AtvStatus, "AtvStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                   .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
               ));
        }
    }
}
