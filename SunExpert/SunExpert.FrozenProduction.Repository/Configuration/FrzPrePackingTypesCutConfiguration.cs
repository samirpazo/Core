using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public class FrzPrePackingTypesCutConfiguration : EntityTypeConfiguration<FrzPrePackingTypesCut>
    {
        public FrzPrePackingTypesCutConfiguration() : this("dbo") { }

        public FrzPrePackingTypesCutConfiguration(string shema)
        {
            ToTable("FrzPrePackingTypesCut", shema);
            HasKey(x => x.CtcID);
            Property(x => x.CtcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.prePacking).WithMany(a => a.FrzTypesCut).HasForeignKey(b => b.CppID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("FrzPrePackingTypesCut_I")
               ).Update(u => u.HasName("FrzPrePackingTypesCut_U")));
        }
    }
}
