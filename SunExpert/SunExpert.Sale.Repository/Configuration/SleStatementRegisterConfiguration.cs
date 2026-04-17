using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.Repository
{
    internal sealed class SleStatementRegisterConfiguration : EntityTypeConfiguration<SleStatementRegister>
    {
        public SleStatementRegisterConfiguration() : this("dbo") { }
        public SleStatementRegisterConfiguration(string schema)
        {
            ToTable("SleStatementRegister", schema);
            HasKey(x => x.StrID);
            Property(x => x.StrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("SleStatementRegister_I")
                )

                .Update(u =>
                    u.HasName("SleStatementRegister_U")
                )
            );
        }
    }
}
