using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfChamberPositionConfiguration : EntityTypeConfiguration<PrfChamberPosition>
    {

        public PrfChamberPositionConfiguration() : this("dbo") { }

        public PrfChamberPositionConfiguration(string schema)
        {
            ToTable("PrfChamberPositions", schema);
            HasKey(x => x.ChpID);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfChamberPosition_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfChamberPosition_U")
                   )

            );
        }
    }
}
