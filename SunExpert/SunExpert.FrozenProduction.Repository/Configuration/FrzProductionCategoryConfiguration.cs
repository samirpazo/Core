using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzProductionCategoryConfiguration : EntityTypeConfiguration<FrzProductionCategory>
    {
        public FrzProductionCategoryConfiguration() : this("dbo")
        {

        }
        public FrzProductionCategoryConfiguration(string schema)
        {
            ToTable("FrzProductionCategory", schema);
            HasKey(x => x.PdcID);
            //Property(x => x.TehID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);        


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzProductionCategory_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzProductionCategory_U")
                )

            );
        }
    }
}
