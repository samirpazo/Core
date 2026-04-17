using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasHarvestScheduleMaterialConfiguration : EntityTypeConfiguration<TasHarvestScheduleMaterial>
    {
        public TasHarvestScheduleMaterialConfiguration() : this("dbo") { }
        public TasHarvestScheduleMaterialConfiguration(string schema)
        {
            ToTable("TasHarvestScheduleMaterial", schema);
            HasKey(x => x.MtrId);
            Property(x => x.MtrId).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            HasRequired(b => b.TasHarvestScheduleForeman).WithMany(a => a.DetailsMaterial).HasForeignKey(b => b.GfrID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("TasHarvestScheduleMaterial_I")
                    .Parameter(p => p.GfrID, "GfrID")
                    .Parameter(P => P.ArcID, "ArcID")
                    .Parameter(p => p.MtrMaterial, "MtrMaterial")
                    .Parameter(p => p.MtrQuantity, "MtrQuantity")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                //.Parameter(P => P.MtrUnit, "MtrUnit")
                ).Update(u =>
                    u.HasName("TasHarvestScheduleMaterial_U")
                    .Parameter(p => p.MtrId, "MtrId")
                    .Parameter(p => p.GfrID, "GfrID")
                    .Parameter(P => P.ArcID, "ArcID")
                    .Parameter(p => p.MtrMaterial, "MtrMaterial")
                    .Parameter(p => p.MtrQuantity, "MtrQuantity")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                //.Parameter(P => P.MtrUnit, "MtrUnit"))
                ));

            /*.Update(u =>
            u.HasName("El sp")
            .Parameter(p => p.IdMaterial, "IdMaterial")
            .Parameter(p => p.Quantity, "Quantity")
            .Parameter(P => P.Unit, "Unit")));*/
        }
    }
}
