using SunExpert.Accounting.Domain.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.Accounting.Repository
{
    public class CntAccountingPeriodConfiguration : EntityTypeConfiguration<CntAccountingPeriod>
    {
        public CntAccountingPeriodConfiguration() : this("dbo") { }

        public CntAccountingPeriodConfiguration(string schema)
        {
            ToTable("CntAccountingPeriod", schema);
            HasKey(x => x.CjnID);
            Property(x => x.CjnID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("CntAccountingPeriod_I"))
                .Update(u => u.HasName("CntAccountingPeriod_U"))
            );
        }
    }
}
