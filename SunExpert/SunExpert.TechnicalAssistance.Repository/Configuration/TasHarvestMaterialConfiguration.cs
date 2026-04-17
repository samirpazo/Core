using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasHarvestMaterialConfiguration : EntityTypeConfiguration<TasHarvestMaterial>
    {
        public TasHarvestMaterialConfiguration() : this("dbo") { }

        public TasHarvestMaterialConfiguration(string schema)
        {
            ToTable("TasHarvestMaterial", schema);
            HasKey(x => x.HmaID);
            Property(x => x.HmaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
             x.Insert(i =>
             i.HasName("TasHarvestMaterial_I")
             .Parameter(p => p.DedID, "DedID")
             .Parameter(p => p.ArtID, "ArtID")
             .Parameter(p => p.HmaDescription, "HmaDescription")
             .Parameter(p => p.HmaStatus, "HmaStatus")
             .Parameter(p => p.SecStatus, "SecStatus")
             .Parameter(p => p.UsrCreateID, "UsrCreateID")

             )
             .Update(u =>
             u.HasName("TasHarvestMaterial_U")
             .Parameter(p => p.HmaID, "HmaID")
             .Parameter(p => p.DedID, "DedID")
             .Parameter(p => p.ArtID, "ArtID")
             .Parameter(p => p.HmaDescription, "HmaDescription")
             .Parameter(p => p.HmaStatus, "HmaStatus")
             .Parameter(p => p.SecStatus, "SecStatus")
             .Parameter(p => p.UsrCreateID, "UsrCreateID")
             .Parameter(p => p.UsrUpdateID, "UsrUpdateID")

             )
            );

        }
    }
}

