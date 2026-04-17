using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasVarietyConfiguration : EntityTypeConfiguration<TasVariety>
    {
        public TasVarietyConfiguration() : this("dbo") { }

        public TasVarietyConfiguration(string schema)
        {
            ToTable("TasVarietyConfiguration", schema);
            //HasKey(x => x.VrtID);
            // Property(x => x.VrtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasVariety_I")
                //.Parameter(p => p.VrtID, "VrtID")
                .Parameter(p => p.DedID, "DedID")
                .Parameter(p => p.VrtDescription, "VrtDescription")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                  .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
   )


            .Update(u =>
                u.HasName("dbo.TasVariety_U")
                .Parameter(p => p.VrtID, "VrtID")
                .Parameter(p => p.DedID, "DedID")
                .Parameter(p => p.VrtDescription, "VrtDescription")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                 .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
               ));
        }
    }
}
