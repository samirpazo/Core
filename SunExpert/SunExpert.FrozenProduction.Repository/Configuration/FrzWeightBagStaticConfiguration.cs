using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzWeightBagStaticConfiguration : EntityTypeConfiguration<FrzWeightBagStatic>
    {
        public FrzWeightBagStaticConfiguration() : this("dbo") { }

        public FrzWeightBagStaticConfiguration(string shema)
        {
            ToTable("FrzWeightBagStatic", shema);
            HasKey(x => x.WbsID);
            Property(x => x.WbsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.frzAssemblyStatic).WithMany(a => a.DataWeightBags).HasForeignKey(b => b.FasID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.FrzWeightBagStatic_I")
               ).Update(u => u.HasName("dbo.FrzWeightBagStatic_U")));
        }
    }
}
