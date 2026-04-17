using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasTransportCosteConfiguration : EntityTypeConfiguration<TasTransportCoste>
    {
        public TasTransportCosteConfiguration() : this("dbo") { }

        public TasTransportCosteConfiguration(string schema)
        {
            ToTable("TasTransportCoste", schema);
            HasKey(x => x.Tcc);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasTransportCoste_I")

               ).Update(u =>
                   u.HasName("dbo.TasTransportCoste_U")
               ));
        }
    }
}
