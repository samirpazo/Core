using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    internal sealed class MngVehicleConfiguration : EntityTypeConfiguration<MngVehicle>
    {
        public MngVehicleConfiguration() : this("dbo") { }
        public MngVehicleConfiguration(string schema)
        {
            ToTable("MngVehicle", schema);
            HasKey(x => x.VehID);
            Property(x => x.VehID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.MngVehicle_I")
                )
            .Update(u =>
                u.HasName("dbo.MngVehicle_U")
                ));
        }
    }
}
