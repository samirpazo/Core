using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public class FrzMaturationStateParamConfiguration : EntityTypeConfiguration<FrzMaturationStateParam>
    {
        public FrzMaturationStateParamConfiguration() : this("dbo") { }

        public FrzMaturationStateParamConfiguration(string schema)
        {
            ToTable("FrzMaturationStateParam", schema);
            HasKey(x => x.MspID);
            Property(x => x.MspID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzMaturationStateParam_I")
                    )

                .Update(u =>
                    u.HasName("dbo.FrzMaturationStateParam_U")
                )

            );
        }
    }
}
