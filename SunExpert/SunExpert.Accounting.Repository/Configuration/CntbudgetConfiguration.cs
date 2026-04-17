using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Accounting.Domain.Entity;

namespace SunExpert.Accounting.Repository
{
    public class CntbudgetConfiguration : EntityTypeConfiguration<CntBudget>
    {
        public CntbudgetConfiguration() : this("dbo") { }

        public CntbudgetConfiguration(string schema)
        {
            ToTable("CntBudget", schema);
            HasKey(x => x.BgtID);
            Property(x => x.BgtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasMany(q => q.BudgetDetail).WithRequired(x => x.CntBudget).HasForeignKey(x => x.BgtID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("CntBudget_I"))
                .Update(u => u.HasName("CntBudget_U"))
            );

        }

    }
}
