using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.Repository
{
    internal sealed class SleDriverCommitmentConfiguration : EntityTypeConfiguration<SleDriverCommitment>
    {
        public SleDriverCommitmentConfiguration() : this("dbo") { }

        public SleDriverCommitmentConfiguration(string schema)
        {
            ToTable("SleDriverCommitment", schema);
            HasKey(x => x.DcmID);
            Property(x => x.DcmID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(
                        i => i.HasName("SleDriverCommitment_I")
                    )
                .Update(u => u.HasName("SleDriverCommitment_U"))

                );
        }
    }
}
