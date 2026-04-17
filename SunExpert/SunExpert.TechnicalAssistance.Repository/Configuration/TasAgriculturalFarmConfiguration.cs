using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasAgriculturalFarmConfiguration : EntityTypeConfiguration<TasAgriculturalFarm>
    {
        public TasAgriculturalFarmConfiguration() : this("dbo") { }
        public TasAgriculturalFarmConfiguration(string schema)
        {
            ToTable("TasAgriculturalFarm", schema);
            HasKey(x => x.FagID);
            Property(x => x.FagID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            // No mapear FagGeom en operaciones CRUD estándar; la geometría se gestiona por endpoints específicos
            Ignore(x => x.FagGeom);

            MapToStoredProcedures(x =>
            x.Insert(i => i.HasName("dbo.TasAgriculturalFarm_I"))


            .Update(u =>
                u.HasName("dbo.TasAgriculturalFarm_U")
                ));
        }

    }
}
