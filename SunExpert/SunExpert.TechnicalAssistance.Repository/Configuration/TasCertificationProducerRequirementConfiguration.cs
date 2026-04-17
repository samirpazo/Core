using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public sealed class TasCertificationProducerRequirementConfiguration : EntityTypeConfiguration<TasCertificationProducerRequirement>
    {
        public TasCertificationProducerRequirementConfiguration() : this("dbo") { }

        public TasCertificationProducerRequirementConfiguration(string schema)
        {
            ToTable("TasCertificationProducerRequirement");
            HasKey(x => x.CprID);
            Property(x => x.CprID).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasCertificationProducerRequirement_I")
                        .Parameter(p => p.CpID, "CpID")
                        .Parameter(p => p.CrqID, "CrqID")
                        .Parameter(p => p.CprObservation, "CprObservation")
                        .Parameter(p => p.CprMeets, "CprMeets")
                        .Parameter(p => p.SecStatus, "SecStatus")
                        .Parameter(p => p.UsrCreateID, "UsrCreateID")
                        .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )

            .Update(u =>
                u.HasName("dbo.TasCertificationProducerRequirement_U")
                    .Parameter(p => p.CprID, "CprID")
                    .Parameter(p => p.CpID, "CpID")
                    .Parameter(p => p.CrqID, "CrqID")
                    .Parameter(p => p.CprObservation, "CprObservation")
                    .Parameter(p => p.CprMeets, "CprMeets")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            );
        }

    }
}
