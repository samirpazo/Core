using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Sale.Domain;

namespace SunExpert.Sale.Repository
{
    internal sealed class SleProjectionWeekConfiguration : EntityTypeConfiguration<SleProjectionWeek>
    {
        public SleProjectionWeekConfiguration() : this("dbo") { }
        public SleProjectionWeekConfiguration(string schema)
        {
            ToTable("SleProjectionWeek", schema);
            HasKey(x => x.SpwID);
            Property(x => x.SpwID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.SpwWeek);
            Ignore(x => x.SpwTotal);
            Ignore(x => x.SpwContainer);
            Ignore(x => x.SpwPallet);
            Ignore(x => x.SpwDateEnd);

            MapToStoredProcedures(x =>
                x.Insert(
                    i => i.HasName("SleProjectionWeek_I")
                    )
                    .Update(u => u.HasName("SleProjectionWeek_U")
                    )
            );
        }
    }
}