using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzPackingResponsibleLinesConfiguration : EntityTypeConfiguration<FrzPackingResponsibleLinesDetail>
    {
        public FrzPackingResponsibleLinesConfiguration() : this("dbo") { }

        public FrzPackingResponsibleLinesConfiguration(string schema)
        {
            ToTable("FrzPackingResponsibleLines", schema);
            HasKey(x => x.PrlID);
            HasRequired(b => b.FrzPackingLinesOutProcess).WithMany(a => a.FrzPackingResponsibleLinesDetail).HasForeignKey<int>(b => (int)b.PlpID);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingResponsibleLines_I")
                )
                .Update(u =>
                    u.HasName("FrzPackingResponsibleLines_U")
                )
            );
        }
    }
}
