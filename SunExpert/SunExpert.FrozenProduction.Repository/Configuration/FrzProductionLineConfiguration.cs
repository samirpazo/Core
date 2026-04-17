using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzProductionLineConfiguration : EntityTypeConfiguration<FrzProductionLine>
    {
        public FrzProductionLineConfiguration() : this("dbo") { }

        public FrzProductionLineConfiguration(string schema)
        {
            ToTable("FrzProductionLine", schema);
            HasKey(x => x.LncID);
            //Property(x => x.TehID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);        


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzProductionLine_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzProductionLine_U")
                )

            );
        }
    }
}
