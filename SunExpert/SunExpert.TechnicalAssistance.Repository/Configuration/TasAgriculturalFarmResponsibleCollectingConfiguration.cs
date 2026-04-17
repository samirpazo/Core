using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasAgriculturalFarmResponsibleCollectingConfiguration : EntityTypeConfiguration<TasAgriculturalFarmResponsibleCollecting>
    {
        public TasAgriculturalFarmResponsibleCollectingConfiguration() : this("dbo") { }

        public TasAgriculturalFarmResponsibleCollectingConfiguration(string schema)
        {
            ToTable("TasAgriculturalFarmResponsibleCollectingConfiguration", schema);
            HasKey(x => x.FrcID);
            Property(x => x.FrcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasAgriculturalFarmResponsibleCollecting_I")
            )
                .Update(u =>
                    u.HasName("dbo.TasAgriculturalFarmResponsibleCollecting_U")
                )
            );
        }
    }
}
