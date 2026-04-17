using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasTechnicalVisitConfiguration : EntityTypeConfiguration<TasTechnicalVisit>
    {
        public TasTechnicalVisitConfiguration() : this("dbo") { }
        public TasTechnicalVisitConfiguration(string schema)
        {
            ToTable("TasTechnicalVisit", schema);
            HasKey(x => x.TvID);
            Property(x => x.TvID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //insertar en tasvisitarticle
            HasMany(e => e.DetailsMaterial).WithRequired(e => e.TechnicalVisitC);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasTechnicalVisit_I")
                //.Parameter(p => p.TvDate, "TvDate")
                //.Parameter(p => p.NtpID, "NtpID")
                //.Parameter(p => p.TvStatus, "TvStatus")
                //.Parameter(p => p.TypeVisit, "TypeVisit")
                //.Parameter(p => p.SecStatus, "SecStatus")
                //.Parameter(p => p.TvCultiveID, "TvCultiveID")
                //.Parameter(p => p.TvObservation, "TvObservation")
                //.Parameter(p => p.FltID, "FltID")
                )
            .Update(u =>
                u.HasName("dbo.TasTechnicalVisit_U")
               //.Parameter(p => p.TvID, "TvID")
               //.Parameter(p => p.TvDate, "TvDate")
               //.Parameter(p => p.NtpID, "NtpID")
               //.Parameter(p => p.TvStatus, "TvStatus")
               //.Parameter(p => p.TypeVisit, "TypeVisit")
               //.Parameter(p => p.SecStatus, "SecStatus")
               //.Parameter(p => p.TvCultiveID, "TvCultiveID")
               //.Parameter(p => p.TvObservation, "TvObservation")
               //.Parameter(p => p.FltID, "FltID")
               )
            );
        }
    }
}
