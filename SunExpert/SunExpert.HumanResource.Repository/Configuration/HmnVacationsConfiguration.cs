using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnVacationsConfiguration : EntityTypeConfiguration<HmnVacations>
    {
        public HmnVacationsConfiguration() : this("dbo")
        {

        }

        public HmnVacationsConfiguration(string schema)
        {
            ToTable("HmnVacations", schema);
            HasKey(x => x.VctID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnVacations_I"))
                .Update(u => u.HasName("dbo.HmnVacations_U"))
            );
        }
    }
}
