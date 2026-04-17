using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasHarvestScheduleConfiguration : EntityTypeConfiguration<TasHarvestSchedule>
    {
        public TasHarvestScheduleConfiguration() : this("dbo") { }
        public TasHarvestScheduleConfiguration(string schema)
        {
            ToTable("TasHarvestSchedule", schema);
            HasKey(x => x.HvsID);
            Property(x => x.HvsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //la configuracion solo va en los detalles
            //HasMany(e => e.DetailsMaterial).WithRequired(e => e.HarvestScheduleC);
            HasMany(e => e.DetailsTransport).WithRequired(e => e.TasHarvestSchedule);
            HasMany(e => e.DetailsGenForeman).WithRequired(e => e.HarvestScheduleC);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
            i.HasName("TasHarvestSchedule_I")
            //.Parameter(p => p.HvsID, "HvsID")//Agregado
            .Parameter(p => p.CmpID, "CmpID")
            .Parameter(p => p.HvsDate, "HvsDate")
            .Parameter(p => p.TypeService, "TypeService")
            .Parameter(p => p.TypeOrigin, "TypeOrigin")
            .Parameter(p => p.TypeCultive, "TypeCultive")
            .Parameter(p => p.TypeCrop, "TypeCrop")
            .Parameter(p => p.TypeDestination, "TypeDestination")
            .Parameter(p => p.TypeProcessingPlant, "TypeProcessingPlant")
            .Parameter(P => P.TypeBaler, "TypeBaler")
              .Parameter(p => p.TypeCharge, "TypeCharge")
            .Parameter(p => p.FagID, "FagID")
              .Parameter(p => p.FltID, "FltID")
                  .Parameter(p => p.PrdID, "PrdID")
            .Parameter(p => p.VrtID, "VrtID")
            .Parameter(p => p.HvsQuantity, "HvsQuantity")
             .Parameter(P => P.SecStatus, "SecStatus")
             .Parameter(p => p.UsrCreateID, "UsrCreateID")
             .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
             .Parameter(p => p.GenSuperviceID, "GenSuperviceID")
            )
            .Update(u =>
            u.HasName("TasHarvestSchedule_U")
            .Parameter(p => p.CmpID, "CmpID")
            .Parameter(p => p.HvsDate, "HvsDate")
            .Parameter(p => p.TypeService, "TypeService")
            .Parameter(p => p.TypeOrigin, "TypeOrigin")
            .Parameter(p => p.TypeCultive, "TypeCultive")
            .Parameter(p => p.TypeCrop, "TypeCrop")
            .Parameter(p => p.TypeDestination, "TypeDestination")
            .Parameter(p => p.TypeProcessingPlant, "TypeProcessingPlant")
            .Parameter(P => P.TypeBaler, "TypeBaler")
            .Parameter(p => p.FagID, "FagID")
            .Parameter(p => p.VrtID, "VrtID")
                .Parameter(p => p.PrdID, "PrdID")
                .Parameter(p => p.FltID, "FltID")
                .Parameter(p => p.TypeCharge, "TypeCharge")
            .Parameter(p => p.HvsQuantity, "HvsQuantity")
             .Parameter(P => P.SecStatus, "SecStatus")
             .Parameter(p => p.UsrCreateID, "UsrCreateID")
             .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
             .Parameter(p => p.GenSuperviceID, "GenSuperviceID")
            ));
        }
    }
}
