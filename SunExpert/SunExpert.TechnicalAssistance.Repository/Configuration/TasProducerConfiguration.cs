using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasProducerConfiguration : EntityTypeConfiguration<TasProducer>
    {
        public TasProducerConfiguration() : this("dbo") { }
        public TasProducerConfiguration(string schema)
        {
            ToTable("TasProducer", schema);
            HasKey(x => x.PrdID);
            Property(x => x.PrdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasProducer_I")
                //.Parameter(p => p.FagID, "FagID")
                .Parameter(p => p.PrdCardCode, "PrdCardCode")
                .Parameter(p => p.PrdCardName, "PrdCardName")
                .Parameter(p => p.TypeProducer, "TypeProducer")
                .Parameter(p => p.TypeSupplier, "TypeSupplier")
                //.Parameter(p => p.PrdNumberCertificate, "PrdNumberCertificate")
                //.Parameter(p => p.PrdCode, "PrdCode")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.PrdStatus, "PrdStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.PrsID, "PrsID")
                .Parameter(p => p.PrdStatusSap, "PrdStatusSap")
                )

            .Update(u =>
                u.HasName("dbo.TasProducer_U")
                .Parameter(p => p.PrdID, "PrdID")
                .Parameter(p => p.PrsID, "PrsID")

                .Parameter(p => p.PrdCardCode, "PrdCardCode")
                .Parameter(p => p.PrdCardName, "PrdCardName")
                .Parameter(p => p.TypeProducer, "TypeProducer")
                .Parameter(p => p.TypeSupplier, "TypeSupplier")
                //.Parameter(p => p.PrdNumberCertificate, "PrdNumberCertificate")
                //.Parameter(p => p.PrdCode, "PrdCode")
                .Parameter(p => p.PrdStatus, "PrdStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                //.Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.PrdStatusSap, "PrdStatusSap")
                )
            );
        }
    }
}
