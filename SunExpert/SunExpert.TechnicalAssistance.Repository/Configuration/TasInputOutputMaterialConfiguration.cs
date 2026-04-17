using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasInputOutputMaterialConfiguration : EntityTypeConfiguration<TasInputOutputMaterial>
    {
        public TasInputOutputMaterialConfiguration() : this("dbo") { }

        public TasInputOutputMaterialConfiguration(string schema)
        {
            ToTable("TasInputOutputMaterial", schema);
            HasKey(x => x.IomID);
            Property(x => x.IomID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.IomObservation).HasMaxLength(500);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.IomDateCreate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasInputOutputMaterial_I")
                        .Parameter(p => p.DrvID, "DrvID")
                        .Parameter(p => p.VehID, "VehID")
                        .Parameter(p => p.PrsID, "PrsID")
                        .Parameter(p => p.IomObservation, "IomObservation")
                        .Parameter(p => p.IomStatus, "IomStatus")
                        .Parameter(p => p.CcmCode, "CcmCode")
                        .Parameter(p => p.SecStatus, "SecStatus")
                        .Parameter(p => p.UsrCreateID, "UsrCreateID")
                        .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )

                .Update(u =>
                    u.HasName("dbo.TasInputOutputMaterial_U")
                    .Parameter(p => p.IomID, "IomID")
                    .Parameter(p => p.DrvID, "DrvID")
                    .Parameter(p => p.VehID, "VehID")
                    .Parameter(p => p.PrsID, "PrsID")
                    .Parameter(p => p.IomObservation, "IomObservation")
                    .Parameter(p => p.IomStatus, "IomStatus")
                    .Parameter(p => p.CcmCode, "CcmCode")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );

        }
    }
}
