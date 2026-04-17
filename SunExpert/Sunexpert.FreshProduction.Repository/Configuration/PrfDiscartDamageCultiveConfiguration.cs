using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class PrfDiscartDamageCultiveConfiguration : EntityTypeConfiguration<PrfDiscartDamageCultive>
    {

        public PrfDiscartDamageCultiveConfiguration() : this("dbo") { }


        public PrfDiscartDamageCultiveConfiguration(string schema)
        {
            ToTable("PrfDiscartDamageCultive", schema);
            HasKey(x => x.DdcID);
            Property(x => x.DdcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.DdcDescription).HasMaxLength(32);
            Property(x => x.DdcAbbreviation).HasMaxLength(8);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfDiscartDamageCultive_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfDiscartDamageCultive_U")
                )

            );

        }

    }
}
