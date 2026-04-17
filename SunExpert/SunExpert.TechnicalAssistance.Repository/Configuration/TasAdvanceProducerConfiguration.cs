using SunExpert.TechnicalAssistance.Domain;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasAdvanceProducerConfiguration : EntityTypeConfiguration<TasAdvanceProducer>
    {

        public TasAdvanceProducerConfiguration() : this("dbo") { }

        public TasAdvanceProducerConfiguration(string schema)
        {

            ToTable("TasAdvanceProducer", schema);
            HasKey(x => x.AdpID);
            //Property(x => x.AdpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            // propiedad de navegación inversa en el Detail
            //HasMany(x => x.AdvanceProducerDetail).WithRequired(d => d.AdvanceProducer).HasForeignKey(d => d.AdpID);
                       
            //.WillCascadeOnDelete(false)

            MapToStoredProcedures(x =>
                  x.Insert(i => i.HasName("dbo.TasAdvanceProducer_I"))
                  .Update(u => u.HasName("dbo.TasAdvanceProducer_U"))
              );
        }
    }
}
