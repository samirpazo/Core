using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasSubZoneConfiguration : EntityTypeConfiguration<TasSubZon>
    {
        public TasSubZoneConfiguration() : this("dbo") { }

        public TasSubZoneConfiguration(string schema)
        {
            ToTable("TasSubZone", schema);
            HasKey(x => x.SzoID);
            Property(x => x.SzoID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasSubZone_I")
                .Parameter(p => p.ZonID, "ZonID")
                .Parameter(p => p.SzoDescription, "SzoDescription")
                .Parameter(p => p.SzoStatus, "SzoStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                   .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            .Update(u =>
                u.HasName("dbo.TasSubZone_U")
                .Parameter(p => p.SzoID, "SzoID")
                .Parameter(p => p.ZonID, "ZonID")
                .Parameter(p => p.SzoDescription, "SzoDescription")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.SzoStatus, "SzoStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                   .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
               )
            );
        }
    }
}
