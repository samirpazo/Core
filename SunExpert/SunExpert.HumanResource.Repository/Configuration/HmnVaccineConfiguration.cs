using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnVaccineConfiguration : EntityTypeConfiguration<HmnVaccine>
    {
        public HmnVaccineConfiguration() : this("dbo") { }

        public HmnVaccineConfiguration(string schema)
        {
            ToTable("HmnVaccine", schema);
            HasKey(x => x.VacID);
            Property(x => x.VacID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnVaccine_I")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.CtmID, "CtmID")
                .Parameter(p => p.TypeVaccine, "TypeVaccine")
                .Parameter(p => p.TypeDose, "TypeDose")
                .Parameter(p => p.VacDescription, "VacDescription")
                .Parameter(p => p.VacAttach1, "VacAttach1")
                .Parameter(p => p.VacDate, "VacDate")
                .Parameter(p => p.VacDateEmitionDni, "VacDateEmitionDni")
                .Parameter(p => p.VacDateEndDni, "VacDateEndDni")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.HmnVaccine_U")
                .Parameter(p => p.VacID, "VacID")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.CtmID, "CtmID")
                .Parameter(p => p.TypeVaccine, "TypeVaccine")
                .Parameter(p => p.TypeDose, "TypeDose")
                .Parameter(p => p.VacDescription, "VacDescription")
                .Parameter(p => p.VacAttach1, "VacAttach1")
                .Parameter(p => p.VacDate, "VacDate")
                .Parameter(p => p.VacDateEmitionDni, "VacDateEmitionDni")
                .Parameter(p => p.VacDateEndDni, "VacDateEndDni")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
           ));
        }
    }
}
