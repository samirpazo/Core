using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzTreatmentConfiguration : EntityTypeConfiguration<FrzTreatment>
    {
        public FrzTreatmentConfiguration() : this("dbo") { }

        public FrzTreatmentConfiguration(string schema)
        {
            ToTable("FrzTreatment", schema);
            HasKey(x => x.TtmID);
            Property(x => x.TtmID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.TtmDate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzTreatment_I")

                    )

                .Update(u =>
                    u.HasName("dbo.FrzTreatment_U")
                )

            );
        }

    }
}
