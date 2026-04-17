using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzAssemblyBigBoxDetailConfiguration : EntityTypeConfiguration<FrzAssemblyBigBoxDetail>
    {
        public FrzAssemblyBigBoxDetailConfiguration() : this("dbo") { }

        public FrzAssemblyBigBoxDetailConfiguration(string shema)
        {
            ToTable("FrzAssemblyBigBoxDetail", shema);
            HasKey(x => x.AbdID);
            Property(x => x.AbdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.frzAssemblyBigBox).WithMany(a => a.FrzAssemblyBigBoxDetails).HasForeignKey(b => b.AbbID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("FrzAssemblyBigBoxDetail_I")
               ).Update(u => u.HasName("FrzAssemblyBigBoxDetail_U")));
        }
    }
}
