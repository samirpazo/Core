using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public sealed class TasProducerContractConfiguration : EntityTypeConfiguration<TasProducerContract>
    {
        public TasProducerContractConfiguration() : this("dbo") { }

        public TasProducerContractConfiguration(string schema)
        {
            ToTable("TasProducerContract");
            HasKey(x => x.PctID);
            Property(x => x.PctID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasProducerContract_I")
                )

                .Update(i =>
                    i.HasName("dbo.TasProducerContract_U")
                )
            );
        }
    }
}
