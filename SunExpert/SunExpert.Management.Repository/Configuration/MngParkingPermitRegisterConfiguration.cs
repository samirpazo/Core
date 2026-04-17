using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain.Entity;

namespace SunExpert.Management.Repository.Configuration
{
    public sealed class MngParkingPermitRegisterConfiguration : EntityTypeConfiguration<MngParkingPermitRegister>
    {
        public MngParkingPermitRegisterConfiguration() : this("dbo") { }

        public MngParkingPermitRegisterConfiguration(string schema)
        {
            ToTable("MngParkingPermitRegister", schema);
            HasKey(x => x.PprID);
            Ignore(x => x.DateIncome);
            Ignore(x => x.DateExitLunch);
            Ignore(x => x.DateIncomeLunch);
            Ignore(x => x.DateExit);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>

            x.Insert(i =>

                i.HasName("MngParkingPermitRegister_I")
                    )
                .Update(u => u.HasName("MngParkingPermitRegister_U"))
                );
        }
    }
}
