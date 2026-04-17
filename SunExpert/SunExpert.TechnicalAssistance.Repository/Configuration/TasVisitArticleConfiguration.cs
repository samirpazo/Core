using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasVisitArticleConfiguration : EntityTypeConfiguration<TasVisitArticle>
    {
        public TasVisitArticleConfiguration() : this("dbo") { }
        public TasVisitArticleConfiguration(string schema)
        {
            ToTable("TasVisitArticle", schema);
            HasKey(x => x.TvaID);
            Property(x => x.TvaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(b => b.TechnicalVisitC).WithMany(a => a.DetailsMaterial).HasForeignKey(b => b.TvID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("TasVisitArticle_I")
                    .Parameter(p => p.AtvID, "AtvID")
                    .Parameter(P => P.TvID, "TvID")
                    .Parameter(p => p.TvaQuantity, "TvaQuantity")
                    .Parameter(p => p.Unit, "Unit")
                    .Parameter(P => P.SecStatus, "SecStatus")
                ).Update(u =>
                    u.HasName("TasVisitArticle_U")
                    .Parameter(p => p.TvaID, "TvaID")
                     .Parameter(p => p.AtvID, "AtvID")
                    .Parameter(P => P.TvID, "TvID")
                    .Parameter(p => p.TvaQuantity, "TvaQuantity")
                    .Parameter(p => p.Unit, "Unit")
                    .Parameter(P => P.SecStatus, "SecStatus")
                ));
        }
    }
}
