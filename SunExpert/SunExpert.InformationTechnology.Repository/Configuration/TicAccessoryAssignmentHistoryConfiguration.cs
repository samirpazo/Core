using SunExpert.InformationTechnology.Domain.Entity;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicAccessoryAssignmentHistoryConfiguration : EntityTypeConfiguration<TicAccessoryAssignmentHistory>
    {
        public TicAccessoryAssignmentHistoryConfiguration() : this("dbo") { }

        public TicAccessoryAssignmentHistoryConfiguration(string schema)
        {
            ToTable("TicAccessoryAssignmentHistory", schema);
            HasKey(x => x.AahcID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicAccessoryAssignmentHistory_I")
                )
                .Update(u =>
                    u.HasName("dbo.TicAccessoryAssignmentHistory_U")
                )
            );
        }
    }
}
