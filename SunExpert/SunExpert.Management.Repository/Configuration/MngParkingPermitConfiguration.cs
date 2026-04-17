using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain.Entity;

namespace SunExpert.Management.Repository.Configuration
{
    public sealed class MngParkingPermitConfiguration : EntityTypeConfiguration<MngParkingPermit>
    {
        public MngParkingPermitConfiguration() : this("dbo") { }

        public MngParkingPermitConfiguration(string schema)
        {
            ToTable("MngParkingPermit", schema);
            HasKey(x => x.PkpID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>

            x.Insert(i =>

                i.HasName("MngParkingPermit_I")
                    )
                .Update(u => u.HasName("MngParkingPermit_U"))
                );
        }

    }
}
