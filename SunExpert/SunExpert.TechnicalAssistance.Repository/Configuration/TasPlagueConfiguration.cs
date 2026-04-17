using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasPlagueConfiguration : EntityTypeConfiguration<TasPlague>
    {
        public TasPlagueConfiguration() : this("dbo") { }

        public TasPlagueConfiguration(string schema)
        {
            ToTable("TasPlagueConfiguration", schema);
            HasKey(x => x.PlID);
            Property(x => x.PlID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);



            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasPlague_I")
                .Parameter(p => p.PlDescription, "PlDescription")
                .Parameter(p => p.PlStatus, "PlStatus")
                 .Parameter(p => p.DedID, "DedID")
                .Parameter(p => p.SecStatus, "SecStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                   .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            .Update(u =>
                u.HasName("dbo.TasPlague_U")
                .Parameter(p => p.PlID, "PlID")
               .Parameter(p => p.PlDescription, "PlDescription")
                .Parameter(p => p.PlStatus, "PlStatus")
                 .Parameter(p => p.DedID, "DedID")
                .Parameter(p => p.SecStatus, "SecStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                   .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
               )
            );
        }
    }
}
