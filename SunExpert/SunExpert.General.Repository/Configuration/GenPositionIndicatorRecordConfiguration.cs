using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository.Configuration
{
    public class GenPositionIndicatorRecordConfiguration : EntityTypeConfiguration<GenPositionIndicatorRecord>
    {
        public GenPositionIndicatorRecordConfiguration() : this("dbo") { }

        public GenPositionIndicatorRecordConfiguration(string schema)
        {
            ToTable("GenPositionIndicatorRecord", schema);
            HasKey(x => x.PirID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.GenPositionIndicatorRecord_I")
                    )

                .Update(u =>
                    u.HasName("dbo.GenPositionIndicatorRecord_U")
                )

            );
        }
    }
}
