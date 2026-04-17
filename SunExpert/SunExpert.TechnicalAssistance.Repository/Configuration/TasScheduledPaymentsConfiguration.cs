using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public class TasScheduledPaymentsConfiguration : EntityTypeConfiguration<TasScheduledPayments>
    {

        public TasScheduledPaymentsConfiguration() : this("dbo")
        {

        }

        public TasScheduledPaymentsConfiguration(string schema)
        {
            ToTable("TrsScheduledPayments", schema);
            HasKey(x => x.SpsId);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasScheduledPayments_I"))
            .Update(u =>
                u.HasName("dbo.TasScheduledPayments_U"))
            );
        }
    }
}
