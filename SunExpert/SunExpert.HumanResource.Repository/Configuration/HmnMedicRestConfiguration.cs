using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public class HmnMedicRestConfiguration : EntityTypeConfiguration<HmnMedicRest>
    {
        public HmnMedicRestConfiguration() : this("dbo") { }
        public HmnMedicRestConfiguration(string schema)
        {
            ToTable("HmnMedicRest", schema);
            HasKey(x => x.MdrID);
            Property(x => x.MdrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //AQUI LE FALTA AGREGAR LA RELACION
            HasRequired(b => b.HmnWorker)
                 .WithMany(a => a.HmnMedicRest)
                  .HasForeignKey<int>(b => b.WacID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnMedicRest_I")
                .Parameter(p => p.WacID, "WacID")
                .Parameter(p => p.MdrDiagnosis, "MdrDiagnosis")
                .Parameter(p => p.TypeMedicalCertificate, "TypeMedicalCertificate")
                .Parameter(p => p.MdrCertificateNumber, "MdrCertificateNumber")
                .Parameter(p => p.MdrObservation, "MdrObservation")
                .Parameter(p => p.MdrTreatingDoctor, "MdrTreatingDoctor")
                .Parameter(p => p.MdrCodDoctor, "MdrCodDoctor")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.HmnMedicRest_U")
                .Parameter(p => p.MdrID, "MdrID")
                .Parameter(p => p.WacID, "WacID")
                .Parameter(p => p.MdrDiagnosis, "MdrDiagnosis")
                .Parameter(p => p.TypeMedicalCertificate, "TypeMedicalCertificate")
                .Parameter(p => p.MdrCertificateNumber, "MdrCertificateNumber")
                .Parameter(p => p.MdrObservation, "MdrObservation")
                .Parameter(p => p.MdrTreatingDoctor, "MdrTreatingDoctor")
                .Parameter(p => p.MdrCodDoctor, "MdrCodDoctor")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")));
        }

    }
}
