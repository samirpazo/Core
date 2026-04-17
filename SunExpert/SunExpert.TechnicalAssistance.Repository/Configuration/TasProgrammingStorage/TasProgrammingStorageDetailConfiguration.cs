using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasProgrammingStorageDetailConfiguration : EntityTypeConfiguration<TasProgrammingStorageDetail>
    {
        public TasProgrammingStorageDetailConfiguration() : this("dbo") { }
        public TasProgrammingStorageDetailConfiguration(string schema)
        {
            ToTable("TasProgrammingStorageDetail", schema);
            HasKey(x => x.PsdID);
            Property(x => x.PsdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(b => b.TasProgrammingStorage).WithMany(a => a.TasProgrammingStorageDetail).HasForeignKey(b => b.PseID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                     i.HasName("TasProgrammingStorageDetail_I")
                ).Update(u =>
                   u.HasName("dbo.TasProgrammingStorageDetail_U")

            ));
        }
    }

}

