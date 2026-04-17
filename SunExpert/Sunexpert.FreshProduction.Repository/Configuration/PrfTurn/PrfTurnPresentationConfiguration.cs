using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class PrfTurnPresentationConfiguration : EntityTypeConfiguration<PrfTurnPresentation>
    {

        public PrfTurnPresentationConfiguration() : this("dbo") { }


        public PrfTurnPresentationConfiguration(string schema)
        {
            ToTable("PrfTurnPresentation", schema);
            HasKey(x => x.TrpID);
            Property(x => x.TrpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.TrpDateBegin);
            Ignore(x => x.TrpDateEnd);
            Ignore(x => x.TrpStatus);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfTurnPresentation_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfTurnPresentation_U")
                   )

            );
        }


    }
}
