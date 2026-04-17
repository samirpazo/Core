using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Sale.Domain;

namespace SunExpert.Sale.Repository
{
    internal sealed class SleProjectionWeekDetailConfiguration : EntityTypeConfiguration<SleProjectionWeekDetail>
    {
        public SleProjectionWeekDetailConfiguration() : this("dbo") { }
        public SleProjectionWeekDetailConfiguration(string schema)
        {
            ToTable("SleProjectionWeekDetailConfiguration", schema);
            HasKey(x => x.SdpID);
            Property(x => x.SdpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.SdpMonday).HasPrecision(6, 2);
            Property(x => x.SdpTuesday).HasPrecision(6, 2);
            Property(x => x.SdpWednesday).HasPrecision(6, 2);
            Property(x => x.SdpThursday).HasPrecision(6, 2);
            Property(x => x.SdpFriday).HasPrecision(6, 2);
            Property(x => x.SdpSaturday).HasPrecision(6, 2);
            Property(x => x.SdpSunday).HasPrecision(6, 2);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.SdpDays);

            MapToStoredProcedures(x =>
                x.Insert(
                    i => i.HasName("SleProjectionWeekDetail_I")
                    )
                    .Update(u => u.HasName("SleProjectionWeekDetail_U")
                    )
            );
        }
    }
}
