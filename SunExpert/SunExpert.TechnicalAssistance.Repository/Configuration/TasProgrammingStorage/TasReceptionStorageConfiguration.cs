using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasReceptionStorageConfiguration : EntityTypeConfiguration<TasReceptionStorage>
    {

        public TasReceptionStorageConfiguration() : this("dbo") { }

        public TasReceptionStorageConfiguration(string schema)
        {
            ToTable("TasReceptionStorage", schema);
            HasKey(x => x.RseID);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasReceptionStorage_I")
               ).Update(u =>
                   u.HasName("dbo.TasReceptionStorage_U")
               ));

        }
    }
}
