using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public class TasScheduledPaymentsDataConfiguration : EntityTypeConfiguration<TasScheduledPaymentsData>
    {

        public TasScheduledPaymentsDataConfiguration() : this("dbo")
        {

        }

        public TasScheduledPaymentsDataConfiguration(string schema)
        {
            ToTable("TrsScheduledPaymentsData", schema);
            HasKey(x => x.SpdId);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasScheduledPaymentsData_I"))
            .Update(u =>
                u.HasName("dbo.TasScheduledPaymentsData_U"))
            );
        }
    }
}
