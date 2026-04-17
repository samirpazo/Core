using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasReceptionSurveillanceConfiguration : EntityTypeConfiguration<TasReceptionSurveillance>
    {
        public TasReceptionSurveillanceConfiguration() : this("dbo") { }
        public TasReceptionSurveillanceConfiguration(string schema)
        {
            ToTable("TasReceptionSurveilance", schema);
            HasKey(x => x.RcsID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasReceptionSurveillance_I")
                )
                .Update(u =>
                    u.HasName("dbo.TasReceptionSurveillance_U")
                )
            );
        }
    }
}
