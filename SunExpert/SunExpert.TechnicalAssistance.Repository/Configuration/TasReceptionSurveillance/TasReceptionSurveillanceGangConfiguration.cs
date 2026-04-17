using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasReceptionSurveillanceGangConfiguration : EntityTypeConfiguration<TasReceptionSurveillanceGang>
    {
        public TasReceptionSurveillanceGangConfiguration() : this("dbo") { }
        public TasReceptionSurveillanceGangConfiguration(string schema)
        {
            ToTable("TasReceptionSurveilanceGang", schema);
            HasKey(x => x.RcsGngID);
            HasRequired(b => b.TasReceptionSurveillance).WithMany(a => a.itemsGang).HasForeignKey(b => b.RcsID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasReceptionSurveillanceGang_I")
                )
                .Update(u =>
                    u.HasName("dbo.TasReceptionSurveillanceGang_U")
                )
            );
        }
    }
}
