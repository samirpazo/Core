using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public class FrzPackingLinesOutProcessConfiguration : EntityTypeConfiguration<FrzPackingLinesOutProcess>
    {
        public FrzPackingLinesOutProcessConfiguration() : this("dbo") { }

        public FrzPackingLinesOutProcessConfiguration(string schema)
        {
            ToTable("FrzPackingLinesOutProcess", schema);
            HasKey(x => x.PlpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingLinesOutProcess_I")
                )
            /* .Update(u =>
                 u.HasName("FrzPackingLinesOutProcess")
             )*/
            );
        }

    }
}
