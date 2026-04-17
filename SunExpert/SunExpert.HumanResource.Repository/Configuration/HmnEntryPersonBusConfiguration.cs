using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public class HmnEntryPersonBusConfiguration : EntityTypeConfiguration<HmnEntryPersonBus>
    {
        public HmnEntryPersonBusConfiguration() : this("dbo") { }

        public HmnEntryPersonBusConfiguration(string schema)
        {
            ToTable("HmnEntryPersonBus", schema);
            HasKey(x => x.EpbID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("HmnEntryPersonBus_I"))
                .Update(u => u.HasName("HmnEntryPersonBus_U"))
                );
        }
    }
}
