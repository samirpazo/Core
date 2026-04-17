using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain.Entity;

namespace SunExpert.Management.Repository.Configuration
{
    public sealed class MngParkingPermitVehiclesConfiguration : EntityTypeConfiguration<MngParkingPermitVehicles>
    {
        public MngParkingPermitVehiclesConfiguration() : this("dbo") { }

        public MngParkingPermitVehiclesConfiguration(string shema)
        {
            ToTable("MngParkingPermitVehicles", shema);
            HasKey(x => x.PkvID);
            Property(x => x.PkvID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.ParkingPermit).WithMany(a => a.ListVehicle).HasForeignKey(b => b.PkpID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("MngParkingPermitVehicles_I")
               ).Update(u => u.HasName("MngParkingPermitVehicles_U")));
        }
    }
}
