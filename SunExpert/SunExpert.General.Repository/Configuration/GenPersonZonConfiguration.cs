using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository.Configuration
{
    public class GenPersonZonConfiguration : EntityTypeConfiguration<GenPersonZon>
    {
        public GenPersonZonConfiguration()
            : this("dbo")
        {

        }

        public GenPersonZonConfiguration(string schema)
        {
            ToTable("GenPersonZon", schema);
            HasKey(x => x.PrzID);
        }
    }
}
