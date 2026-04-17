using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.Repository
{
    internal sealed class SleSaleProgramConfiguration : EntityTypeConfiguration<SleSaleProgram>
    {
        public SleSaleProgramConfiguration() : this("dbo") { }

        public SleSaleProgramConfiguration(string schema)
        {

            ToTable("SleSaleProgram", schema);
            HasKey(x => x.SpgID);
            Property(x => x.SpgID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.SpgWeek);
            Ignore(x => x.SpgTotal);
            Ignore(x => x.SpgDateEnd);

            MapToStoredProcedures(x =>
                x.Insert(
                    i => i.HasName("SleSaleProgram_I")
                    )
                    .Update(u => u.HasName("SleSaleProgram_U"))
            );

        }
    }
}
