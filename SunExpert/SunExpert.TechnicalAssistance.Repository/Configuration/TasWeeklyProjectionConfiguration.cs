using SunExpert.TechnicalAssistance.Domain;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.TechnicalAssistance.Repository
{



    internal sealed class TasWeeklyProjectionConfiguration : EntityTypeConfiguration<TasWeeklyProjection>
    {
        public TasWeeklyProjectionConfiguration() : this("dbo") { }

        public TasWeeklyProjectionConfiguration(string schema)
        {

            //Guardar Lote
            ToTable("TasWeeklyProjection", schema);
            HasKey(x => x.WptID);
            Property(x => x.WptID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("TasWeeklyProjection_I")

            )
            .Update(u =>
                u.HasName("TasWeeklyProjection_U")

            ));

        }
    }
}
