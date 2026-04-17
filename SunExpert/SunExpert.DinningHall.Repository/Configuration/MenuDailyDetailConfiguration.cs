using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.DinningHall.Domain.Entity;

namespace SunExpert.DinningHall.Repository
{
    class MenuDailyDetailConfiguration : EntityTypeConfiguration<MenuDailyDetail>
    {
        public MenuDailyDetailConfiguration() : this("dbo") { }
        public MenuDailyDetailConfiguration(string schema)
        {
            ToTable("DghMenuDailyDetail", schema);
            HasKey(x => x.MddID);
            Property(x => x.MddID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.MenuDaily)
       .WithMany(a => a.details)
       .HasForeignKey<int>(b => b.MndID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.DghMenuDailyDetail_I")
                .Parameter(p => p.MndID, "MndID")
                .Parameter(p => p.TypeContent, "TypeContent")
                .Parameter(p => p.MddDescription, "MddDescription")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.DghMenuDailyDetail_U")
                .Parameter(p => p.MddID, "MddID")
                 .Parameter(p => p.MndID, "MndID")
                .Parameter(p => p.TypeContent, "TypeContent")
                .Parameter(p => p.MddDescription, "MddDescription")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
        );
        }
    }
}