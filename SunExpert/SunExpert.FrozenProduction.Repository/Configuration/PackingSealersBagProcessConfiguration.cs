using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal class PackingSealersBagProcessConfiguration : EntityTypeConfiguration<FrzPackingSealersBagProccess>
    {
        public PackingSealersBagProcessConfiguration() : this("dbo") { }

        public PackingSealersBagProcessConfiguration(string schema)
        {
            ToTable("FrzPackingSealersBagProccess", schema);
            HasKey(x => x.PbpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingSealersBagProccess_I")
                )
            /* .Update(u =>
                 u.HasName("FrzPackingLinesOutProcess")
             )*/
            );
        }
    }
}
