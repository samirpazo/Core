using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnEducationalLevelConfiguration : EntityTypeConfiguration<HmnEducationalLevel>
    {
        public HmnEducationalLevelConfiguration() : this("dbo")
        {

        }

        public HmnEducationalLevelConfiguration(string schema)
        {
            ToTable("HmnEducationalLevel", schema);
            HasKey(x => x.LveID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnEducationalLevel_I"))
                .Update(u => u.HasName("dbo.HmnEducationalLevel_U"))
            );
        }
    }
}
