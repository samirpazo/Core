using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasCertificationsConfiguration : EntityTypeConfiguration<TasCertifications>
    {
        public TasCertificationsConfiguration() : this("dbo") { }
        public TasCertificationsConfiguration(string schema)
        {
            ToTable("TasCertifications", schema);
            HasKey(x => x.CrtID);
            Property(x => x.CrtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //HasRequired(b => b.FarmLotC).WithMany(a => a.LotCertification).HasForeignKey(b => b.FltID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasCertifications_I")
                    .Parameter(p => p.FltID, "FltID")
                    .Parameter(p => p.TypeCertification, "TypeCertification")
                    .Parameter(p => p.TypeCertificationDetail, "TypeCertificationDetail")
                    .Parameter(p => p.StatusCertification, "StatusCertification")
                    //.Parameter(p => p.TypeCrop, "TypeCrop")
                    //.Parameter(p => p.TypeVariety, "TypeVariety")
                    .Parameter(p => p.CrtCode, "CrtCode")
                    .Parameter(p => p.CrtNumberCertificate, "CrtNumberCertificate")
                    .Parameter(p => p.CrtDateBegin, "CrtDateBegin")
                    .Parameter(p => p.CrtDateEnd, "CrtDateEnd")
                    .Parameter(p => p.CrtObservation, "CrtObservation")
                    .Parameter(p => p.CrtZonaCertified, "CrtZonaCertified")
                    .Parameter(p => p.CrtVolumeCertified, "CrtVolumeCertified")
                    .Parameter(p => p.CrtDateEnd, "CrtDateEnd")
                    .Parameter(p => p.CrtStatus, "CrtStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.CrtNameCertificationFile, "CrtNameCertificationFile")
                    .Parameter(p => p.CrtCertificateHolder, "CrtCertificateHolder")
                    .Parameter(p => p.CrtProcessCertification, "CrtProcessCertification")
                    .Parameter(p => p.CmaID, "CmaID")
                )
                .Update(u =>
                    u.HasName("dbo.TasCertifications_U")
                    .Parameter(p => p.CrtID, "CrtID")
                    .Parameter(p => p.FltID, "FltID")
                    .Parameter(p => p.TypeCertification, "TypeCertification")
                    .Parameter(p => p.TypeCertificationDetail, "TypeCertificationDetail")
                    .Parameter(p => p.StatusCertification, "StatusCertification")
                    //.Parameter(p => p.TypeCrop, "TypeCrop")
                    //.Parameter(p => p.TypeVariety, "TypeVariety")
                    .Parameter(p => p.CrtCode, "CrtCode")
                    .Parameter(p => p.CrtNumberCertificate, "CrtNumberCertificate")
                    .Parameter(p => p.CrtDateBegin, "CrtDateBegin")
                    .Parameter(p => p.CrtDateEnd, "CrtDateEnd")
                    .Parameter(p => p.CrtObservation, "CrtObservation")
                    .Parameter(p => p.CrtZonaCertified, "CrtZonaCertified")
                    .Parameter(p => p.CrtVolumeCertified, "CrtVolumeCertified")
                    .Parameter(p => p.CrtDateEnd, "CrtDateEnd")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.CrtStatus, "CrtStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                    .Parameter(p => p.CrtNameCertificationFile, "CrtNameCertificationFile")
                    .Parameter(p => p.CrtCertificateHolder, "CrtCertificateHolder")
                    .Parameter(p => p.CmaID, "CmaID")
                ));
        }
    }
}
