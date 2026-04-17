using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Configuration
{
    public class LgsRequirementPermitConfiguration : EntityTypeConfiguration<LgsRequirementPermit>
    {

        public LgsRequirementPermitConfiguration() : this("dbo") { }
        public LgsRequirementPermitConfiguration(string schema)
        {
            ToTable("LgsRequirementPermit", schema);
            HasKey(x => x.PerID);
            Property(x => x.PerID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>

                i.HasName("dbo.LgsRequirementPermit_I")

                .Parameter(p => p.CceID, "CceID")
                .Parameter(p => p.BslID, "BslID")
                .Parameter(p => p.TypeCost, "TypeCost")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.PerStatus, "PerStatus")

                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")

                )
            .Update(u =>
                u.HasName("dbo.LgsRequirementPermit_U")
                .Parameter(p => p.PerID, "PerID")
                .Parameter(p => p.CceID, "CceID")
                .Parameter(p => p.BslID, "BslID")
                .Parameter(p => p.TypeCost, "TypeCost")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.PerStatus, "PerStatus")

                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }

    }
}