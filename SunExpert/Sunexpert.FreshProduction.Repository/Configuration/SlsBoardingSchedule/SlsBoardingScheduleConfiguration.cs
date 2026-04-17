using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class SlsBoardingScheduleConfiguration : EntityTypeConfiguration<SlsBoardingSchedule>
    {
        public SlsBoardingScheduleConfiguration() : this("dbo") { }

        public SlsBoardingScheduleConfiguration(string schema)
        {
            ToTable("SlsBoardingSchedule", schema);
            HasKey(x => x.BosID);
            Property(x => x.BosID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.SlsBoardingSchedule_I")
                ).Update
                (i =>
                    i.HasName("dbo.SlsBoardingSchedule_U")
                )
            );
        }

    }
}
