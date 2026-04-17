using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.Repository
{
    internal sealed class SleSaleProgramDetailConfiguration : EntityTypeConfiguration<SleSaleProgramDetail>
    {
        public SleSaleProgramDetailConfiguration() : this("dbo") { }

        public SleSaleProgramDetailConfiguration(string schema)
        {
            ToTable("SleSaleProgramDetail");
            HasKey(x => x.SpdID);
            Property(x => x.SpdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.SleSaleProgram).WithMany(b => b.SleSaleProgramDetails).HasForeignKey(b => b.SpgID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("SleSaleProgramDetail_I")
                )
                .Update(u =>
                    u.HasName("SleSaleProgramDetail_U")
                )
            );
        }
    }
}
