using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasVisitConfiguration : EntityTypeConfiguration<TasVisit>
    {
        public TasVisitConfiguration() : this("dbo") { }
        public TasVisitConfiguration(string schema)
        {
            ToTable("TasVisit", schema);
            HasKey(x => x.VstID);
            Property(x => x.VstID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //Ignore(x => x.SecCreate);
            // Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
              x.Insert(i => i.HasName("TasVisit_I"))
              .Update(u => u.HasName("TasVisit_U"))
              );
        }
    }

}
