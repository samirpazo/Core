using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.__Module__.Domain.Entity;

namespace SunExpert.__Module__.Repository
{
    internal sealed class __Prefix____Entity__Configuration : EntityTypeConfiguration<__Prefix____Entity__>
    {
        public __Prefix____Entity__Configuration() : this("dbo") { }
        public __Prefix____Entity__Configuration(string schema)
        {
            ToTable("__Prefix____Entity__", schema);
            HasKey(x => x.__Id__);
            Property(x => x.__Id__).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.__Prefix____Entity___I"))            
             .Update(u =>
                u.HasName("dbo.__Prefix____Entity___U"))
            );
        }
    }
}