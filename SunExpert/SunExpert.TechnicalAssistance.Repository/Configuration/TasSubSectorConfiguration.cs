using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasSubSectorConfiguration : EntityTypeConfiguration<TasSubSector>
    {
        public TasSubSectorConfiguration() : this("dbo") { }

        public TasSubSectorConfiguration(string schema)
        {
            ToTable("TasSubSectorConfiguration", schema);
            HasKey(x => x.SstrID);
            Property(x => x.SstrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasSubSector_I")
                    .Parameter(p => p.StrID, "StrID")
                    .Parameter(p => p.SstrDescription, "SstrDescription")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.SstrStatus, "SstrStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                )
                .Update(u =>
                    u.HasName("dbo.TasSubSector_U")
                    .Parameter(p => p.StrID, "StrID")
                    .Parameter(p => p.SstrID, "SstrID")
                    .Parameter(p => p.SstrDescription, "SstrDescription")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.SstrStatus, "SstrStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );

        }
    }
}
