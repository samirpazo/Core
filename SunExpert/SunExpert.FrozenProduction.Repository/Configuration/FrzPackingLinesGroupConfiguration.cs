using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzPackingLinesGroupConfiguration : EntityTypeConfiguration<FrzPackingLinesGroup>
    {
        public FrzPackingLinesGroupConfiguration() : this("dbo") { }

        public FrzPackingLinesGroupConfiguration(string schema)
        {
            ToTable("FrzPackingLinesGroup", schema);
            HasKey(x => x.PlgID);
            // HasRequired(b => b.FrzPackingLines).WithMany(a => a.FrzPackingLinesGroup).HasForeignKey<int>(b => (int)b.PklID);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingLinesGroup_I")
                )
                .Update(u =>
                    u.HasName("FrzPackingLinesGroup_U")
                )
            );
        }
    }
}
