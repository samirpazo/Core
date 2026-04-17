using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasHarvestScheduleForemanConfiguration : EntityTypeConfiguration<TasHarvestScheduleForeman>
    {
        public TasHarvestScheduleForemanConfiguration() : this("dbo") { }
        public TasHarvestScheduleForemanConfiguration(string schema)
        {
            ToTable("TasHarvestScheduleForeman", schema);
            HasKey(x => x.GfrID);
            Property(x => x.GfrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.HarvestScheduleC).WithMany(a => a.DetailsGenForeman).HasForeignKey(b => b.HvsID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            HasMany(e => e.DetailsMaterial).WithRequired(e => e.TasHarvestScheduleForeman);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("TasHarvestScheduleForeman_I")
                    .Parameter(p => p.HvsID, "HvsID")
                    .Parameter(p => p.PrdID, "PrdID")
                    .Parameter(p => p.FltID, "FltID")
                    .Parameter(p => p.GenForemanID, "GenForemanID")
                    .Parameter(p => p.HvsQuantityPerson, "HvsQuantityPerson")
                    .Parameter(p => p.HvsQuantityMaterial, "HvsQuantityMaterial")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ).Update(u =>
                    u.HasName("dbo.TasHarvestScheduleForeman_U")
                    .Parameter(p => p.GfrID, "GfrId")
                    .Parameter(p => p.HvsID, "HvsID")
                    .Parameter(p => p.PrdID, "PrdID")
                    .Parameter(p => p.FltID, "FltID")
                    .Parameter(p => p.GenForemanID, "GenForemanID")
                    .Parameter(p => p.HvsQuantityPerson, "HvsQuantityPerson")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                    )
              );
        }
    }

}
