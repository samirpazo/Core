using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnMarkingConfiguration : EntityTypeConfiguration<HmnMarking>
    {
        public HmnMarkingConfiguration() : this("dbo")
        {

        }

        public HmnMarkingConfiguration(string schema)
        {
            ToTable("HmnMarking", schema);
            HasKey(x => x.MrkID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnMarking_I"))
                .Update(u => u.HasName("dbo.HmnMarking_U"))
            );
        }
    }
}
