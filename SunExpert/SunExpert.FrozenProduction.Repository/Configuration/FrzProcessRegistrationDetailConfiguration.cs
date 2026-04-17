using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzProcessRegistrationDetailConfiguration : EntityTypeConfiguration<FrzProcessRegistrationDetail>
    {
        public FrzProcessRegistrationDetailConfiguration() : this("dbo") { }

        public FrzProcessRegistrationDetailConfiguration(string schema)
        {
            ToTable("FrzProcessRegistrationDetail", schema);
            HasKey(x => x.FpdID);
            Property(x => x.FpdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(b => b.DataProcessRegistration).WithMany(a => a.DataProcessRegistrationDetail).HasForeignKey(b => b.FprID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.FpdDate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzProcessRegistrationDetail_I")

                    )

                .Update(u =>
                    u.HasName("dbo.FrzProcessRegistrationDetail_U")
                )

            );
        }
    }
}
