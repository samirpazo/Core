using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public class FrzPrePackingTypesCultiveConfiguration : EntityTypeConfiguration<FrzPrePackingTypesCultive>
    {
        public FrzPrePackingTypesCultiveConfiguration() : this("dbo") { }

        public FrzPrePackingTypesCultiveConfiguration(string shema)
        {
            ToTable("FrzPrePackingTypesCultive", shema);
            HasKey(x => x.CtpID);
            Property(x => x.CtpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.prePacking).WithMany(a => a.FrzTypesCultive).HasForeignKey(b => b.CppID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("FrzPrePackingTypesCultive_I")
               ).Update(u => u.HasName("FrzPrePackingTypesCultive_U")));
        }
    }
}
