using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public sealed class TasCertificationProducerConfiguration : EntityTypeConfiguration<TasCertificationProducer>
    {
        public TasCertificationProducerConfiguration() : this("dbo") { }

        public TasCertificationProducerConfiguration(string schema)
        {
            ToTable("TasCertificationProducer");
            HasKey(x => x.CpID);
            Property(x => x.CpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasCertificationProducer_I")
                        .Parameter(p => p.PrdID, "PrdID")
                        .Parameter(p => p.FagID, "FagID")
                        .Parameter(p => p.CsID, "CsID")
                        .Parameter(p => p.SecStatus, "SecStatus")
                        .Parameter(p => p.UsrCreateID, "UsrCreateID")
                        .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )

                .Update(i =>
                    i.HasName("dbo.TasCertificationProducer_I")
                        .Parameter(p => p.CpID, "CpID")
                        .Parameter(p => p.PrdID, "PrdID")
                        .Parameter(p => p.FagID, "FagID")
                        .Parameter(p => p.CsID, "CsID")
                        .Parameter(p => p.SecStatus, "SecStatus")
                        .Parameter(p => p.UsrCreateID, "UsrCreateID")
                        .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );
        }
    }
}
