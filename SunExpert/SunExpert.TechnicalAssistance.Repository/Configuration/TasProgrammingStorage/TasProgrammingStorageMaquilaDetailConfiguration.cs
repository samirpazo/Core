using SunExpert.TechnicalAssistance.Domain;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasProgrammingStorageMaquilaDetailConfiguration : EntityTypeConfiguration<TasProgrammingStorageMaquilaDetail>
    {
        public TasProgrammingStorageMaquilaDetailConfiguration() : this("dbo") { }
        public TasProgrammingStorageMaquilaDetailConfiguration(string schema)
        {
            ToTable("TasProgrammingStorageMaquilaDetail", schema);
            HasKey(x => x.PsdID);
            Property(x => x.PsdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(b => b.TasProgrammingStorageMaquila).WithMany(a => a.TasProgrammingStorageMaquilaDetail).HasForeignKey(b => b.PseID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                     i.HasName("TasProgrammingStorageMaquilaDetail_I")
                ).Update(u =>
                   u.HasName("dbo.TasProgrammingStorageMaquilaDetail_U")
            
            ));
        }
    }

}

