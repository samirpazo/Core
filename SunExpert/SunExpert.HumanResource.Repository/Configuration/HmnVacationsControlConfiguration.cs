using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnVacationsControlConfiguration : EntityTypeConfiguration<HmnVacationsControl>
    {
        public HmnVacationsControlConfiguration() : this("dbo")
        {

        }

        public HmnVacationsControlConfiguration(string schema)
        {
            ToTable("HmnVacationsControl", schema);
            HasKey(x => x.VccID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnVacationsControl_I"))
                .Update(u => u.HasName("dbo.HmnVacationsControl_U"))
            );
        }
    }
}
