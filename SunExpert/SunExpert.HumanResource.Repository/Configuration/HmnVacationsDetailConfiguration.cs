using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnVacationsDetailConfiguration : EntityTypeConfiguration<HmnVacationsDetail>
    {
        public HmnVacationsDetailConfiguration() : this("dbo")
        {

        }

        public HmnVacationsDetailConfiguration(string schema)
        {
            ToTable("HmnVacationsDetail", schema);
            HasKey(x => x.VcdID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnVacationsDetail_I"))
                .Update(u => u.HasName("dbo.HmnVacationsDetail_U"))
            );
        }
    }
}
