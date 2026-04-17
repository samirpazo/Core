using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.Repository
{
    internal sealed class ExtLiquidationExpenseConfiguration : EntityTypeConfiguration<ExtLiquidationExpense>
    {
        public ExtLiquidationExpenseConfiguration() : this("dbo") { }

        public ExtLiquidationExpenseConfiguration(string schema)
        {
            ToTable("ExtLiquidationExpense", schema);
            HasKey(x => x.EleID);
            Property(x => x.EleID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                        i.HasName("dbo.ExtLiquidationExpense_I")
                    )
                .Update(u =>
                        u.HasName("dbo.ExtLiquidationExpense_U")
                    )
            );
        }
    }
}
