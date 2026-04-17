using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasPlagueCultiveConfiguration : EntityTypeConfiguration<TasPlagueCultive>
    {
        public TasPlagueCultiveConfiguration() : this("dbo") { }

        public TasPlagueCultiveConfiguration(string schema)
        {
            ToTable("TasPlagueCultiveConfiguration", schema);
            HasKey(x => x.PcID);
            Property(x => x.PcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);



            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasPlagueCultive_I")
                .Parameter(p => p.PlID, "PlID")
                .Parameter(p => p.DedID, "DedID")
                 .Parameter(p => p.PcStatus, "PcStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                   .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            .Update(u =>
                u.HasName("dbo.TasPlagueCultive_U")
                .Parameter(p => p.PcID, "PcID")
                .Parameter(p => p.PlID, "PlID")
                .Parameter(p => p.DedID, "DedID")
                 .Parameter(p => p.PcStatus, "PcStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                   .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
               )
            );
        }
    }
}
