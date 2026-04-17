using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasPaymentCategoryDetailConfiguration : EntityTypeConfiguration<TasPaymentCategoryDetail>
    {
        public TasPaymentCategoryDetailConfiguration() : this("dbo") { }



        public TasPaymentCategoryDetailConfiguration(string schema)
        {
            ToTable("TasPaymentCategoryDetailConfiguration", schema);
            HasKey(x => x.DctgID);
            // Property(x => x.VrtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasPaymentCategoryDetail_I")
   )
            .Update(u =>
                u.HasName("dbo.TasPaymentCategoryDetail_U")
               ));
        }
    }
}
