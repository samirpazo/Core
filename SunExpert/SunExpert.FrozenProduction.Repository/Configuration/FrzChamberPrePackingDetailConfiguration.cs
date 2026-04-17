using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzChamberPrePackingDetailConfiguration : EntityTypeConfiguration<FrzChamberPrePackingDetail>
    {
        public FrzChamberPrePackingDetailConfiguration() : this("dbo") { }

        public FrzChamberPrePackingDetailConfiguration(string shema)
        {
            ToTable("FrzChamberPrePackingDetail", shema);
            HasKey(x => x.CpdID);
            //Property(x => x.CpdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //HasRequired(b => b.PrePacking).WithMany(a => a.ListPackingDetails).HasForeignKey(b => b.CppID);
            HasRequired(b => b.PrePacking).WithMany(a => a.ListPackingDetails).HasForeignKey<int>(b => (int)b.CppID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("FrzChamberPrePackingDetail_I")
               ).Update(u => u.HasName("FrzChamberPrePackingDetail_U")));
        }
    }
}
