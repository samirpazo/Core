using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasInputOutputMaterialDetailConfiguration : EntityTypeConfiguration<TasInputOutputMaterialDetail>
    {
        public TasInputOutputMaterialDetailConfiguration() : this("dbo") { }

        public TasInputOutputMaterialDetailConfiguration(string schema)
        {
            ToTable("TasInputOutputMaterialDetail", schema);
            HasKey(x => x.IodID);
            Property(x => x.IodID);
            Property(x => x.IodID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasInputOutputMaterialDetail_I")
                        .Parameter(p => p.IomID, "IomID")
                        .Parameter(p => p.ArtID, "ArtID")
                        .Parameter(p => p.IodCount, "IodCount")
                        .Parameter(p => p.IodColor, "IodColor")
                        .Parameter(p => p.IodEmpty, "IodEmpty")
                        .Parameter(p => p.IodFull, "IodFull")
                        .Parameter(p => p.SecStatus, "SecStatus")
                        .Parameter(p => p.UsrCreateID, "UsrCreateID")
                        .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )

                .Update(u =>
                    u.HasName("dbo.TasInputOutputMaterialDetail_U")
                    .Parameter(p => p.IodID, "IodID")
                    .Parameter(p => p.IomID, "IomID")
                    .Parameter(p => p.ArtID, "ArtID")
                    .Parameter(p => p.IodCount, "IodCount")
                    .Parameter(p => p.IodColor, "IodColor")
                    .Parameter(p => p.IodEmpty, "IodEmpty")
                    .Parameter(p => p.IodFull, "IodFull")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );
        }
    }
}
