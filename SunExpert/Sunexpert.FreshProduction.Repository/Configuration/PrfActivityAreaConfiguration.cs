using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfActivityAreaConfiguration : EntityTypeConfiguration<PrfActivityArea>
    {
        public PrfActivityAreaConfiguration() : this("dbo") { }

        public PrfActivityAreaConfiguration(string schema)
        {
            ToTable("PrfActivityAreaConfiguration", schema);
            HasKey(x => x.AtaID);
            Property(x => x.AtaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfActivityArea_I")
                )
            .Update(u =>
                u.HasName("dbo.PrfActivityArea_U")
                )
            );
        }
    }
}

