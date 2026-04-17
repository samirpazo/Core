using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasReceptionStorageDetailConfiguration : EntityTypeConfiguration<TasReceptionStorageDetail>
    {

        public TasReceptionStorageDetailConfiguration() : this("dbo") { }

        public TasReceptionStorageDetailConfiguration(string schema)
        {
            ToTable("TasReceptionStorageDetail", schema);
            HasKey(x => x.RsdID);
            HasRequired(b => b.TasReceptionStorage).WithMany(a => a.itemsDetail).HasForeignKey(b => b.RseID);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasReceptionStorageDetail_I")
               ).Update(u =>
                   u.HasName("dbo.TasReceptionStorageDetail_U")
               ));

        }
    }
}
