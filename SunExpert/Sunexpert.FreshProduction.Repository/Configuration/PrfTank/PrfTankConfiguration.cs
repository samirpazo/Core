using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfTankConfiguration : EntityTypeConfiguration<PrfTank>
    {
        public PrfTankConfiguration() : this("dbo") { }
        public PrfTankConfiguration(string schema)
        {
            ToTable("PrfTank", schema);
            HasKey(x => x.TnkID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfTank_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfTank_U")
                )
            );
        }
    }
}
