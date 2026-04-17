using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.DinningHall.Domain.Entity;

namespace SunExpert.DinningHall.Repository
{
    class MenuTypeWorkerConfiguration : EntityTypeConfiguration<MenuTypeWorker>
    {
        public MenuTypeWorkerConfiguration() : this("dbo") { }
        public MenuTypeWorkerConfiguration(string schema)
        {
            ToTable("DghMenuTypeWorker", schema);
            HasKey(x => x.MnwID);
            Property(x => x.MnwID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //   HasMany(e => e.SecOptionChild).WithOptional(e => e.SecOptionParent).HasForeignKey(e => e.OptParent);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.DghMenuTypeWorker_I")

                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.MntID, "MntID")
                .Parameter(p => p.MnwValidityInit, "MnwValidityInit")
                .Parameter(p => p.MnwValidityEnd, "MnwValidityEnd")
                .Parameter(p => p.MnwReason, "MnwReason")
                .Parameter(p => p.MnwStatus, "MnwStatus")
                 .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.MnwEndIsIndeterminate, "MnwEndIsIndeterminate")
                 .Parameter(p => p.MnwIsFree, "MnwIsFree")
            )
            .Update(u =>
                u.HasName("dbo.DghMenuTypeWorker_U")
                .Parameter(p => p.MnwID, "MnwID")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.MntID, "MntID")
                .Parameter(p => p.MnwValidityInit, "MnwValidityInit")
                .Parameter(p => p.MnwValidityEnd, "MnwValidityEnd")
                .Parameter(p => p.MnwReason, "MnwReason")
                .Parameter(p => p.MnwStatus, "MnwStatus")
                 .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.MnwEndIsIndeterminate, "MnwEndIsIndeterminate")
                 .Parameter(p => p.MnwIsFree, "MnwIsFree")
            )
        );
        }
    }
}