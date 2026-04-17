using SunExpert.HumanResource.Domain.Entity;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.HumanResource.Repository
{
    public class HmnHierarchicalLevelConfiguration : EntityTypeConfiguration<HmnHierarchicalLevel>
    {
        public HmnHierarchicalLevelConfiguration() : this("dbo") { }

        public HmnHierarchicalLevelConfiguration(string schema)
        {
            ToTable("HmnHierarchicalLevel", schema);
            HasKey(x => x.HlvID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnHierarchicalLevel_I"))
                .Update(u => u.HasName("dbo.HmnHierarchicalLevel_U"))
            );
        }
    }
}
