using SunExpert.TechnicalAssistance.Domain;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasAdvanceProducerDetailConfiguration : EntityTypeConfiguration<TasAdvanceProducerDetail>
    {
        public TasAdvanceProducerDetailConfiguration() : this("dbo") { }
        public TasAdvanceProducerDetailConfiguration(string schema)
        {

            ToTable("TasAdvanceProducerDetail", schema);
            HasKey(x => x.ApdID);
            //Property(x => x.ApdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.AdvanceProducer).WithMany(x => x.AdvanceProducerDetail).HasForeignKey<int>(x => x.AdpID);

            MapToStoredProcedures(x =>
                  x.Insert(i => i.HasName("dbo.TasAdvanceProducerDetail_I"))
                  .Update(u => u.HasName("dbo.TasAdvanceProducerDetail_U"))
              );
        }
    }
}
