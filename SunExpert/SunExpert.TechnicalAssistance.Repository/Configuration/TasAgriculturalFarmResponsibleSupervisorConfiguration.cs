using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{

    internal sealed class TasAgriculturalFarmResponsibleSupervisorConfiguration : EntityTypeConfiguration<TasAgriculturalFarmResponsibleSupervisor>
    {
        public TasAgriculturalFarmResponsibleSupervisorConfiguration() : this("dbo") { }

        public TasAgriculturalFarmResponsibleSupervisorConfiguration(string schema)
        {
            ToTable("TasAgriculturalFarmResponsibleSupervisorConfiguration", schema);
            HasKey(x => x.FrsID);
            Property(x => x.FrsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasAgriculturalFarmResponsibleSupervisor_I")
                    .Parameter(p => p.FagID, "FagID")
                    .Parameter(p => p.PrsID, "PrsID")
                    .Parameter(p => p.FrsDateBegin, "FrsDateBegin")
                    .Parameter(p => p.FrsDateEnd, "FrsDateEnd")
                    .Parameter(p => p.FrsStatus, "FrsStatus")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
            )
                .Update(u =>
                    u.HasName("dbo.TasAgriculturalFarmResponsibleSupervisor_U")
                    .Parameter(p => p.FrsID, "FrsID")
                    .Parameter(p => p.FagID, "FagID")
                    .Parameter(p => p.PrsID, "PrsID")
                    .Parameter(p => p.FrsDateBegin, "FrsDateBegin")
                    .Parameter(p => p.FrsDateEnd, "FrsDateEnd")
                    .Parameter(p => p.FrsStatus, "FrsStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );
        }
    }
}
