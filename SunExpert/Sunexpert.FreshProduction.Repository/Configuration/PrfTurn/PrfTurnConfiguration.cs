using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfTurnConfiguration : EntityTypeConfiguration<PrfTurn>
    {
        public PrfTurnConfiguration() : this("dbo") { }

        public PrfTurnConfiguration(string schema)
        {
            ToTable("PrfTurn", schema);
            HasKey(x => x.TrnID);
            Property(x => x.TrnID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);
            //Ignore(x => x.TrnDateEnd);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfTurn_I")
                )
            .Update(u =>
                u.HasName("dbo.PrfTurn_U")
               )
            );
        }
    }
}
