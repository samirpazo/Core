
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.Security.Repository.Configuration
{
    public class SecUtilitiesRegistrationConfiguration : EntityTypeConfiguration<SecUtilitiesRegistration>
    {
        public SecUtilitiesRegistrationConfiguration() : this("dbo") { }
        public SecUtilitiesRegistrationConfiguration(string schema)
        {
            ToTable("SecUtilitiesRegistration", schema);
            HasKey(x => x.SurID);
            Property(x => x.SurID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("SecUtilitiesRegistration_I")

            )
            .Update(u =>
                u.HasName("SecUtilitiesRegistration_U")

            )
        );
        }
    }
}


