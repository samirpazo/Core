using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzPackingArmedBoxDetailConfiguration : EntityTypeConfiguration<FrzPackingArmedBoxDetail>
    {
        public FrzPackingArmedBoxDetailConfiguration() : this("dbo") { }

        public FrzPackingArmedBoxDetailConfiguration(string schema)
        {
            ToTable("FrzPackingArmedBoxDetail", schema);
            HasKey(x => x.PxdID);
            Property(x => x.PxdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.armedBox).WithMany(a => a.boxDetails).HasForeignKey(x => x.PaxID);

            //Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingArmedBoxDetail_I")
                 )

                .Update(u =>
                    u.HasName("FrzPackingArmedBoxDetail_U")
                )

            );
        }
    }
}
