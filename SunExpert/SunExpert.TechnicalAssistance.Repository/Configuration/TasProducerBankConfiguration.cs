using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasProducerBankConfiguration : EntityTypeConfiguration<TasProducerBank>
    {
        public TasProducerBankConfiguration() : this("dbo") { }
        public TasProducerBankConfiguration(string schema)
        {
            ToTable("TasProducerBank", schema);
            HasKey(x => x.BnkID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasProducerBank_I"))

            .Update(u =>
                u.HasName("dbo.TasProducerBank_U"))
            );
        }
    }
}
