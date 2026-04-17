using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnGangConfiguration : EntityTypeConfiguration<Hmnquadrille>
    {
        public HmnGangConfiguration() : this("dbo") { }
        public HmnGangConfiguration(string schema)
        {
            ToTable("Hmnquadrille", schema);
            HasKey(x => x.GngID);
            Property(x => x.GngID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.GngDate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.Hmnquadrille_I")
                .Parameter(p => p.GngName, "GngName")
                .Parameter(p => p.SreID, "SreID")
                .Parameter(p => p.SecStatus, "SecStatus")
                )
            .Update(u =>
                u.HasName("dbo.Hmnquadrille_U")
                .Parameter(p => p.GngID, "GngID")
                .Parameter(p => p.GngName, "GngName")
                .Parameter(p => p.SreID, "SreID")
                .Parameter(p => p.SecStatus, "SecStatus")));
        }
    }
}

