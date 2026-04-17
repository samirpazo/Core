using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public class HmnRemoteWorkConfiguration : EntityTypeConfiguration<HmnRemoteWork>
    {
        public HmnRemoteWorkConfiguration() : this("dbo") { }

        public HmnRemoteWorkConfiguration(string schema)
        {
            ToTable("HmnRemoteWork", schema);
            HasKey(x => x.RtwID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("HmnRemoteWork_I"))
                .Update(u => u.HasName("HmnRemoteWork_U"))
                );
        }
    }
}
