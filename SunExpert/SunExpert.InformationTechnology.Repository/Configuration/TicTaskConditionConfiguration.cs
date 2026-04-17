using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicTaskConditionConfiguration : EntityTypeConfiguration<TicTaskCondition>
    {
        public TicTaskConditionConfiguration() : this("dbo") { }

        public TicTaskConditionConfiguration(string schema)
        {
            ToTable("TicTaskCondition", schema);
            HasKey(x => x.TkcID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicTaskCondition_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicTaskCondition_Up")
                )
            );
        }
    }
}

