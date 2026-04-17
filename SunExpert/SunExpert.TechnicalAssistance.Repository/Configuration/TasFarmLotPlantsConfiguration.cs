using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{



    internal sealed class TasFarmLotPlantsConfiguration : EntityTypeConfiguration<TasFarmLotPlants>
    {
        public TasFarmLotPlantsConfiguration() : this("dbo") { }

        public TasFarmLotPlantsConfiguration(string schema)
        {

            ToTable("TasFarmLotPlants", schema);
            HasKey(x => x.FlpID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("TasFarmLotPlants_I")

            )
            .Update(u =>
                u.HasName("TasFarmLotPlants_U")

            ));

        }
    }
}
