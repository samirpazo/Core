using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{



    internal sealed class TasFarmLotPhoneConfiguration : EntityTypeConfiguration<TasFarmLotPhone>
    {
        public TasFarmLotPhoneConfiguration() : this("dbo") { }

        public TasFarmLotPhoneConfiguration(string schema)
        {

            ToTable("TasFarmLotPhone", schema);
            HasKey(x => x.FlpID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("TasFarmLotPhone_I")

            )
            .Update(u =>
                u.HasName("TasFarmLotPhone_U")

            ));

        }
    }
}
