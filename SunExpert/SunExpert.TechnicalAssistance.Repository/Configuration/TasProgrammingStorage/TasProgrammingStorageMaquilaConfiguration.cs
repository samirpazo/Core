using SunExpert.TechnicalAssistance.Domain;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasProgrammingStorageMaquilaConfiguration : EntityTypeConfiguration<TasProgrammingStorageMaquila>
    {

        public TasProgrammingStorageMaquilaConfiguration() : this("dbo") { }

        public TasProgrammingStorageMaquilaConfiguration(string schema)
        {
            ToTable("TasProgrammingStorageMaquila", schema);
            HasKey(x => x.PseID);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasProgrammingStorageMaquila_I")
               ).Update(u =>
                   u.HasName("dbo.TasProgrammingStorageMaquila_U")
               ));

        }

    }
}
