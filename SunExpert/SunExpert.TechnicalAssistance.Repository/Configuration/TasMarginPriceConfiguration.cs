using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasMarginPriceConfiguration : EntityTypeConfiguration<TasMarginPrice>
    {
        public TasMarginPriceConfiguration() : this("dbo") { }

        public TasMarginPriceConfiguration(string schema)
        {
            ToTable("TasMarginPriceConfiguration", schema);
            HasKey(x => x.MprID);
            // Property(x => x.VrtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasMarginPrice_I")
                //.Parameter(p => p.VrtID, "VrtID")
                .Parameter(p => p.CfpID, "CfpID")
                .Parameter(p => p.MprPoints, "MprPonits")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                  .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
   )


            .Update(u =>
                u.HasName("dbo.TasMarginPrice_U")
                .Parameter(p => p.MprID, "MprID")
                .Parameter(p => p.CfpID, "CfpID")
                .Parameter(p => p.MprPoints, "MprPoints")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                 .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
               ));
        }
    }
}
