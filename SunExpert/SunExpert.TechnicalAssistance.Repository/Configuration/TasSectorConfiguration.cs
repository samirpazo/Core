using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasSectorConfiguration : EntityTypeConfiguration<TasSector>
    {
        public TasSectorConfiguration() : this("dbo") { }

        public TasSectorConfiguration(string schema)
        {
            ToTable("TasSector", schema);
            HasKey(x => x.StrID);
            Property(x => x.StrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasSector_I")
                    .Parameter(p => p.StrDescription, "StrDescription")
                    .Parameter(p => p.StrStatus, "StrStatus")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                )
                .Update(u =>
                    u.HasName("dbo.TasSector_U")
                    .Parameter(p => p.StrID, "StrID")
                    .Parameter(p => p.StrDescription, "StrDescription")
                    .Parameter(p => p.StrStatus, "StrStatus")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );

        }
    }
}
