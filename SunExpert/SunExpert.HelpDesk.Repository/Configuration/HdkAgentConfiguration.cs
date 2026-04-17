using System.Data.Entity.ModelConfiguration;
using SunExpert.HelpDesk.Domain.Entity;

namespace SunExpert.HelpDesk.Repository
{
    internal sealed class HdkAgentConfiguration : EntityTypeConfiguration<HdkAgent>
    {
        public HdkAgentConfiguration() : this("dbo") { }

        public HdkAgentConfiguration(string schema)
        {
            ToTable("HdkAgent", schema);
            HasKey(x => x.AgeID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("HdkAgent_I"))
                .Update(u => u.HasName("HdkAgent_U"))
            );
        }
    }
}
