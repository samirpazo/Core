using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal class FrzChamberReEntryConfiguration : EntityTypeConfiguration<FrzChamberReEntry>
    {
        public FrzChamberReEntryConfiguration() : this("dbo") { }

        public FrzChamberReEntryConfiguration(string schema)
        {
            ToTable("FrzChamberReEntry", schema);
            HasKey(x => x.CreID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzChamberReEntry_I")
                )
                .Update(u =>
                    u.HasName("FrzChamberReEntry_U")
                )
            );
        }
    }
}
