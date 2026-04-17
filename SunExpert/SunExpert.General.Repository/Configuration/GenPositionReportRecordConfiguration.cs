using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository.Configuration
{
    public class GenPositionReportRecordConfiguration : EntityTypeConfiguration<GenPositionReportRecord>
    {
        public GenPositionReportRecordConfiguration() : this("dbo") { }

        public GenPositionReportRecordConfiguration(string schema)
        {
            ToTable("GenPositionReportRecord", schema);
            HasKey(x => x.RrpID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.GenPositionReportRecord_I")
                    )

                .Update(u =>
                    u.HasName("dbo.GenPositionReportRecord_U")
                )

            );
        }
    }
}
