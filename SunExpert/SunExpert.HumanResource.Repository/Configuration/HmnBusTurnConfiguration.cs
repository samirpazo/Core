using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public class HmnBusTurnConfiguration : EntityTypeConfiguration<HmnBusTurn>
    {
        public HmnBusTurnConfiguration() : this("dbo") { }

        public HmnBusTurnConfiguration(string schema)
        {
            ToTable("HmnBusTurn", schema);
            HasKey(x => x.BtrID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("HmnBusTurn_I"))
                .Update(u => u.HasName("HmnBusTurn_U"))
                );
        }
    }
}
