using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecOptionConfiguration : EntityTypeConfiguration<SecOption>
    {
        public SecOptionConfiguration() : this("dbo") { }
        public SecOptionConfiguration(string schema)
        {
            ToTable("SecOption", schema);
            HasKey(x => x.OptID);
            Property(x => x.OptID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasMany(e => e.SecOptionChild).WithOptional(e => e.SecOptionParent).HasForeignKey(e => e.OptParent);
            //    HasMany(e => e.SecUserOption).WithRequired(e => e.SecOption);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecOption_I")
                .Parameter(p => p.OptName, "OptName")
                .Parameter(p => p.OptOrder, "OptOrder")
                .Parameter(p => p.OptIcon, "OptIcon")
                .Parameter(p => p.OptParent, "OptParent")
                .Parameter(p => p.TypeOption, "TypeOption")
                .Parameter(p => p.OptShowMobile, "OptShowMobile")
            )
            .Update(u =>
                u.HasName("dbo.SecOption_U")
                .Parameter(p => p.OptID, "OptID")
                .Parameter(p => p.OptName, "OptName")
                .Parameter(p => p.OptOrder, "OptOrder")
                .Parameter(p => p.OptIcon, "OptIcon")
                .Parameter(p => p.OptParent, "OptParent")
                .Parameter(p => p.TypeOption, "TypeOption")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.OptShowMobile, "OptShowMobile")
            )
        );
        }
    }
}
