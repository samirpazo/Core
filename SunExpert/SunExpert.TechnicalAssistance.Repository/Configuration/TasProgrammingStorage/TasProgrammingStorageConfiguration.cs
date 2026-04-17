using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasProgrammingStorageConfiguration : EntityTypeConfiguration<TasProgrammingStorage>
    {

        public TasProgrammingStorageConfiguration() : this("dbo") { }

        public TasProgrammingStorageConfiguration(string schema)
        {
            ToTable("TasProgrammingStorage", schema);
            HasKey(x => x.PseID);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasProgrammingStorage_I")
               ).Update(u =>
                   u.HasName("dbo.TasProgrammingStorage_U")
               ));

        }

    }
}
