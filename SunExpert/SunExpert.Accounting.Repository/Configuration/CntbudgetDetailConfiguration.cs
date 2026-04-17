using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Accounting.Domain.Entity;

namespace SunExpert.Accounting.Repository
{
    public class CntbudgetDetailConfiguration : EntityTypeConfiguration<CntbudgetDetail>
    {
        public CntbudgetDetailConfiguration() : this("dbo") { }

        public CntbudgetDetailConfiguration(string schema)
        {
            ToTable("CntBudgetDetail", schema);
            HasKey(x => x.BgdID);
            Property(x => x.BgdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("CntbudgetDetail_I"))
                .Update(u => u.HasName("CntbudgetDetail_U"))
            );

        }

    }
}



