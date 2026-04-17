using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    internal sealed class MngProgrammingVehicleConfiguration : EntityTypeConfiguration<MngProgrammingVehicle>
    {
        public MngProgrammingVehicleConfiguration() : this("dbo") { }
        public MngProgrammingVehicleConfiguration(string schema)
        {
            ToTable("MngProgrammingVehicle", schema);
            HasKey(x => x.PrgID);
            Property(x => x.PrgID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.MngProgrammingVehicle_I")
                )
            .Update(u =>
                u.HasName("dbo.MngProgrammingVehicle_U")
                ));
        }
    }
}
