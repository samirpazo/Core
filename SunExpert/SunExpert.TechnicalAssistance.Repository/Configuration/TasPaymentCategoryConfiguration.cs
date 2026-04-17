using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;


namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasPaymentCategoryConfiguration : EntityTypeConfiguration<TasPaymentCategory>
    {
        public TasPaymentCategoryConfiguration() : this("dbo") { }

        public TasPaymentCategoryConfiguration(string schema)
        {
            ToTable("TasPaymentCategoryConfiguration", schema);
            HasKey(x => x.CtgID);
            Property(x => x.CtgID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasPaymentCategory_I")
                .Parameter(p => p.CtgDescription, "CtgDescription")
                .Parameter(p => p.TypePaymentCategory, "TypePaymentCategory") // se añadieron nuevos campos - karen
                .Parameter(p => p.TypeDiscardCategory, "TypeDiscardCategory") // se añadieron nuevos campos - karen - 30/11/2021
                .Parameter(p => p.TypeCultive, "TypeCultive") // se añadieron nuevos campos - karen
                .Parameter(p => p.CtgStatus, "CtgStatus") // se añadieron nuevos campos - karen
                .Parameter(p => p.SecStatus, "SecStatus") // se añadieron nuevos campos - karen
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
   //   .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
   )
            .Update(u =>
                u.HasName("dbo.TasPaymentCategory_U")
                .Parameter(p => p.CtgID, "CtgID")
                .Parameter(p => p.CtgDescription, "CtgDescription")
                .Parameter(p => p.TypePaymentCategory, "TypePaymentCategory") // se añadieron nuevos campos - karen
                .Parameter(p => p.TypeDiscardCategory, "TypeDiscardCategory") // se añadieron nuevos campos - karen - 30/11/2021
                .Parameter(p => p.TypeCultive, "TypeCultive") // se añadieron nuevos campos - karen
                .Parameter(p => p.CtgStatus, "CtgStatus")// se añadieron nuevos campos - karen
                .Parameter(p => p.SecStatus, "SecStatus") // se añadieron nuevos campos - karen
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
               ));
        }
    }
}

