using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public class FrzPrePackingTypesPackingConfiguration : EntityTypeConfiguration<FrzPrePackingTypesPacking>
    {
        public FrzPrePackingTypesPackingConfiguration() : this("dbo") { }

        public FrzPrePackingTypesPackingConfiguration(string shema)
        {
            ToTable("FrzPrePackingTypesPacking", shema);
            HasKey(x => x.CtgID);
            Property(x => x.CtgID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.prePacking).WithMany(a => a.FrzTypesPacking).HasForeignKey(b => b.CppID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("FrzPrePackingTypesPacking_I")
               ).Update(u => u.HasName("FrzPrePackingTypesPacking_U")));
        }
    }
}
