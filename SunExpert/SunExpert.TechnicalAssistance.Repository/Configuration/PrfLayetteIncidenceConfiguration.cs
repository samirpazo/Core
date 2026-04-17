using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class PrfLayetteIncidenceConfiguration : EntityTypeConfiguration<PrfLayetteIncidence>
    {
        public PrfLayetteIncidenceConfiguration() : this("dbo") { }

        public PrfLayetteIncidenceConfiguration(string schema)
        {
            ToTable("PrfLayetteIncidenceConfiguration", schema);
            HasKey(x => x.LinID);
            Property(x => x.LinID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);



            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfLayetteIncidence_I")
                .Parameter(p => p.LinDescription, "LinDescription")
                .Parameter(p => p.Canastilla, "Canastilla")
                .Parameter(p => p.LinReason, "LinReason")
                .Parameter(p => p.LinStarTime, "LinStarTime")
                .Parameter(p => p.LinEndTime, "LinEndTime")
                .Parameter(p => p.IncidenceID, "IncidenceID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            .Update(u =>
                u.HasName("dbo.PrfLayetteIncidence_U")
                .Parameter(p => p.SecStatus, "SecStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                 .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
               )
            );
        }
    }
}
