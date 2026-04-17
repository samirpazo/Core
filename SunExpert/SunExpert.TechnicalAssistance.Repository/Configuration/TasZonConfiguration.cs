using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasZonConfiguration : EntityTypeConfiguration<TasZon>
    {
        public TasZonConfiguration() : this("dbo") { }

        public TasZonConfiguration(string schema)
        {
            ToTable("TasZonConfiguration", schema);
            HasKey(x => x.ZonID);
            Property(x => x.ZonID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);



            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasZone_I")
                .Parameter(p => p.ZonDescription, "ZonDescription")
                .Parameter(p => p.ZonStatus, "ZonStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                   .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            .Update(u =>
                u.HasName("dbo.TasZone_U")
                .Parameter(p => p.ZonID, "ZonID")
                .Parameter(p => p.ZonDescription, "ZonDescription")
                .Parameter(p => p.ZonStatus, "ZonStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                 .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
               )
            );
        }
    }
}
