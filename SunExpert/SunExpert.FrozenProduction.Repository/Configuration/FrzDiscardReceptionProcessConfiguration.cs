using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzDiscardReceptionProcessConfiguration : EntityTypeConfiguration<FrzDiscardReceptionProcess>
    {
        public FrzDiscardReceptionProcessConfiguration() : this("dbo") { }

        public FrzDiscardReceptionProcessConfiguration(string schema)
        {
            ToTable("FrzDiscardReceptionProcess", schema);
            HasKey(x => x.DrpID);
            Property(x => x.DrpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.DataProcessRegistration).WithMany(a => a.DataDiscardReceptionProcess).HasForeignKey(b => b.FprID);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.DrpDate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzDiscardReceptionProcess_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzDiscardReceptionProcess_U")
                )

            );
        }
    }
}
