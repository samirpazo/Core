using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasAssignLicenseVehicleConfiguration : EntityTypeConfiguration<TasAssignLicenseVehicle>
    {

        public TasAssignLicenseVehicleConfiguration() : this("dbo") { }

        public TasAssignLicenseVehicleConfiguration(string schema)
        {
            ToTable("TasAssignLicenseVehicle", schema);
            HasKey(x => x.cAssignLicenseID);


            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasAssignLicenseVehicle_I")
               ).Update(u =>
                   u.HasName("dbo.TasAssignLicenseVehicle_U")

               ));

        }
    }
}
