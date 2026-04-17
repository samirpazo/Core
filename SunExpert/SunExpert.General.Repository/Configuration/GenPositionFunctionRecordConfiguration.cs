using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository.Configuration
{
    public class GenPositionFunctionRecordConfiguration : EntityTypeConfiguration<GenPositionFunctionRecord>
    {
        public GenPositionFunctionRecordConfiguration() : this("dbo") { }

        public GenPositionFunctionRecordConfiguration(string schema)
        {
            ToTable("GenPositionFunctionRecord", schema);
            HasKey(x => x.PsrID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.GenPositionFunctionRecord_I")
                    )

                .Update(u =>
                    u.HasName("dbo.GenPositionFunctionRecord_U")
                )

            );
        }
    }
}
