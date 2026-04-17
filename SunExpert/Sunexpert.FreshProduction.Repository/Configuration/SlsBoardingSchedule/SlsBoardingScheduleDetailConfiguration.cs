using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class SlsBoardingScheduleDetailConfiguration : EntityTypeConfiguration<SlsBoarningScheduleDetail>
    {
        public SlsBoardingScheduleDetailConfiguration() : this("dbo") { }

        public SlsBoardingScheduleDetailConfiguration(string schema)
        {
            ToTable("PrfBoardingScheduleDetail", schema);
            HasKey(x => x.DbsID);
            Property(x => x.DbsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.SlsBoardingSchedule).WithMany(a => a.SlsBoarningScheduleDetail).HasForeignKey<int>(b => (int)b.BosID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.SlsBoarningScheduleDetail_I")
                ).Update
                (i =>
                    i.HasName("dbo.SlsBoarningScheduleDetail_U")
                )
            );
        }

    }
}
