using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenNaturalPersonDriverConfiguration : EntityTypeConfiguration<GenNaturalPersonDriver>
    {
        public GenNaturalPersonDriverConfiguration() : this("dbo") { }
        public GenNaturalPersonDriverConfiguration(string schema)
        {
            ToTable("GenNaturalPersonDriver", schema);
            HasKey(x => x.NpdID);
            Property(x => x.NpdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //HasKey(x => x.NtpID);
            //Property(x => x.NtpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i => i.HasName("dbo.GenNaturalPersonDriver_I"))
            .Update(u => u.HasName("dbo.GenNaturalPersonDriver_U")));
        }
    }
}
