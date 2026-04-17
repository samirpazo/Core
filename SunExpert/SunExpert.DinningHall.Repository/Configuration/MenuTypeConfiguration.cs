using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.DinningHall.Domain.Entity;

namespace SunExpert.DinningHall.Repository
{
    internal sealed class MenuTypeConfiguration : EntityTypeConfiguration<MenuType>
    {
        public MenuTypeConfiguration() : this("dbo") { }
        public MenuTypeConfiguration(string schema)
        {
            ToTable("DghMenuType", schema);
            HasKey(x => x.MntID);
            Property(x => x.MntID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //   HasMany(e => e.SecOptionChild).WithOptional(e => e.SecOptionParent).HasForeignKey(e => e.OptParent);
            //  Ignore(x => x.SecCreate);
            //  Ignore(x => x.SecUpdate);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.DghMenuType_I")
                .Parameter(p => p.MntName, "MntName")
                .Parameter(p => p.MntAbbreviature, "MntAbbreviature")
                .Parameter(p => p.MntDescription, "MntDescription")
                .Parameter(p => p.MntValidityDate, "MntValidityDate")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.MntStatus, "MntStatus")
                 .Parameter(p => p.MntIsPrincipal, "MntIsPrincipal")
            )
            .Update(u =>
                u.HasName("dbo.DghMenuType_U")
                .Parameter(p => p.MntID, "MntID")
                .Parameter(p => p.MntName, "MntName")
                .Parameter(p => p.MntAbbreviature, "MntAbbreviature")
                .Parameter(p => p.MntDescription, "MntDescription")
                .Parameter(p => p.MntValidityDate, "MntValidityDate")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.MntStatus, "MntStatus")
                  .Parameter(p => p.MntIsPrincipal, "MntIsPrincipal")
            )
        );
        }
    }
}

