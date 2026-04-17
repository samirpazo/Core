using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{

    internal class FrzLinesPackingOutConfiguration : EntityTypeConfiguration<FrzLinesPackingOut>
    {
        public FrzLinesPackingOutConfiguration() : this("dbo") { }

        public FrzLinesPackingOutConfiguration(string schema)
        {
            ToTable("FrzPackingLinesOut", schema);
            HasKey(x => x.PloID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingLinesOut_I")
                )
                .Update(u =>
                    u.HasName("FrzPackingLinesOut_U")
                )
            );
        }
    }
}
