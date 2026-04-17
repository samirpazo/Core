using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfReceptionFreshUnloadConfiguration : EntityTypeConfiguration<PrfReceptionFreshUnload>
    {
        public PrfReceptionFreshUnloadConfiguration() : this("dbo") { }

        public PrfReceptionFreshUnloadConfiguration(string schema)
        {
            ToTable("PrfReceptionFreshUnload", schema);
            HasKey(x => x.RftID);
            Property(x => x.RftID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //Ignore(x => x.TrnID);
            //Ignore(x => x.RftDateBegin);
            //Ignore(x => x.RftDateEnd);
            //Ignore(x => x.TypeDoorFresh);
            //Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfReceptionFreshUnload_I")
                )
            .Update(u =>
                u.HasName("dbo.PrfReceptionFreshUnload_U")
               )
            );
        }
    }
}
