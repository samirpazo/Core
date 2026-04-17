using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository.Configuration
{
    internal sealed class GenCompanyConfiguration : EntityTypeConfiguration<GenCompany>
    {
        public GenCompanyConfiguration() : this("dbo") { }

        public GenCompanyConfiguration(string schema)
        {
            ToTable("GenCompany", schema);
            HasKey(x => x.CpyID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("GenCompany_I")
                )
                .Update(u =>
                    u.HasName("GenCompany_U")
                )
            );
        }
    }
}
