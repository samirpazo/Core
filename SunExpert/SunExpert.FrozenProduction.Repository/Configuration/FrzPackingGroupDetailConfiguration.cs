using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzPackingGroupDetailConfiguration : EntityTypeConfiguration<FrzPackingGroupDetail>
    {
        public FrzPackingGroupDetailConfiguration() : this("dbo") { }

        public FrzPackingGroupDetailConfiguration(string schema)
        {
            ToTable("FrzPackingGroupDetail", schema);
            HasKey(x => x.PgdID);
            Property(x => x.PgdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.frzPackingGroup).WithMany(a => a.frzPackingGroupDetailList).HasForeignKey(x => x.PggID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingGroupDetail_I")
                 )

                .Update(u =>
                    u.HasName("FrzPackingGroupDetail_U")
                )

            );
        }
    }
}
