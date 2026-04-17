using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.DinningHall.Domain.Entity;

namespace SunExpert.DinningHall.Repository
{
    public class MenuDailyConfiguration : EntityTypeConfiguration<MenuDaily>
    {
        public MenuDailyConfiguration() : this("dbo") { }
        public MenuDailyConfiguration(string schema)
        {
            ToTable("DghMenuDaily", schema);
            HasKey(x => x.MndID);
            Property(x => x.MndID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //    HasMany(e => e.MenuDailyDetails).WithOptional(e => e.MenuDaily).HasForeignKey(e => e.MndID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.DghMenuDaily_I")
                .Parameter(p => p.MltID, "MltID")
                .Parameter(p => p.MntID, "MntID")
                .Parameter(p => p.MndDate, "MndDate")
                 .Parameter(p => p.MndReserve, "MndReserve")
                .Parameter(p => p.MndReserveConfirmate, "MndReserveConfirmate")
                .Parameter(p => p.MndExtra, "MndExtra")
                .Parameter(p => p.MndExtraConfirmate, "MndExtraConfirmate")
                .Parameter(p => p.MndUnplanned, "MndUnplanned")
                .Parameter(p => p.MndUnplannedConfirmate, "MndUnplannedConfirmate")
                .Parameter(p => p.MndStatus, "MndStatus")
                .Parameter(p => p.MndObservation, "MndObservation")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.DghMenuDaily_U")
                .Parameter(p => p.MndID, "MndID")
                  .Parameter(p => p.MltID, "MltID")
                .Parameter(p => p.MntID, "MntID")
                .Parameter(p => p.MndDate, "MndDate")
                 .Parameter(p => p.MndReserve, "MndReserve")
                .Parameter(p => p.MndReserveConfirmate, "MndReserveConfirmate")
                .Parameter(p => p.MndExtra, "MndExtra")
                .Parameter(p => p.MndExtraConfirmate, "MndExtraConfirmate")
                .Parameter(p => p.MndUnplanned, "MndUnplanned")
                .Parameter(p => p.MndUnplannedConfirmate, "MndUnplannedConfirmate")
                .Parameter(p => p.MndStatus, "MndStatus")
                .Parameter(p => p.MndObservation, "MndObservation")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
        );
        }
    }
}