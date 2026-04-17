using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.DinningHall.Domain.Entity;

namespace SunExpert.DinningHall.Repository
{
    internal sealed class DhgMenuReviewConfiguration : EntityTypeConfiguration<DhgMenuReview>
    {
        public DhgMenuReviewConfiguration() : this("dbo") { }
        public DhgMenuReviewConfiguration(string schema)
        {
            ToTable("DhgMenuReview", schema);
            HasKey(x => x.MrwID);
            Property(x => x.MrwID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //   HasMany(e => e.SecOptionChild).WithOptional(e => e.SecOptionParent).HasForeignKey(e => e.OptParent);
            //  Ignore(x => x.SecCreate);
            //  Ignore(x => x.SecUpdate);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.DhgMenuReview_I")
            )
            .Update(u =>
                u.HasName("dbo.DhgMenuReview_U")
            )
        );
        }
    }
}

