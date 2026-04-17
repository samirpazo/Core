using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasAsignmentCultiveMaterialConfiguration : EntityTypeConfiguration<TasAsignmentCultiveMaterial>
    {
        public TasAsignmentCultiveMaterialConfiguration() : this("dbo") { }

        public TasAsignmentCultiveMaterialConfiguration(string schema)
        {
            ToTable("TasAsignmentCultiveMaterial", schema);
            HasKey(x => x.CultArcID);
            Property(x => x.CultArcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasAsignmentCultiveMaterial_I")
                    .Parameter(p => p.CultID, "CultID")
                    .Parameter(p => p.ArcID, "ArcID")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )

                .Update(u =>
                    u.HasName("dbo.TasAsignmentCultiveMaterial_U")
                    .Parameter(p => p.CultArcID, "CultArcID")
                    .Parameter(p => p.CultID, "CultID")
                    .Parameter(p => p.ArcID, "ArcID")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );
        }
    }
}
