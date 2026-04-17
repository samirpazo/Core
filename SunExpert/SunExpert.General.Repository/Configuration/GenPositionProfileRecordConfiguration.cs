using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository.Configuration
{
    public class GenPositionProfileRecordConfiguration : EntityTypeConfiguration<GenPositionProfileRecord>
    {
        public GenPositionProfileRecordConfiguration() : this("dbo") { }

        public GenPositionProfileRecordConfiguration(string schema)
        {
            ToTable("GenPositionProfileRecord", schema);
            HasKey(x => x.PpdID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.GenPositionProfileRecord_I")
                    )

                .Update(u =>
                    u.HasName("dbo.GenPositionProfileRecord_U")
                )

            );
        }
    }
}
