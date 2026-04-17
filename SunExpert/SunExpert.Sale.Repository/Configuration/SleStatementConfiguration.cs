using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.Repository
{
    internal sealed class SleStatementConfiguration : EntityTypeConfiguration<SleStatement>
    {
        public SleStatementConfiguration() : this("dbo") { }
        public SleStatementConfiguration(string schema)
        {
            ToTable("SleStatement", schema);
            HasKey(x => x.SttID);
            Property(x => x.SttID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("SleStatement_I")
                )

                .Update(u =>
                    u.HasName("SleStatement_U")
                )
            );
        }
    }
}
