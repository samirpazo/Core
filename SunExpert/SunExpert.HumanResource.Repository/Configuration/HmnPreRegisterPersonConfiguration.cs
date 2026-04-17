using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnPreRegisterPersonConfiguration : EntityTypeConfiguration<HmnPreRegisterPerson>
    {
        public HmnPreRegisterPersonConfiguration()
            : this("dbo")
        {

        }

        public HmnPreRegisterPersonConfiguration(string schema)
        {
            ToTable("HmnPreRegisterPerson", schema);
            HasKey(x => x.PrpID);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                        i.HasName("HmnPreRegisterPerson_I")
                )
                .Update(u =>
                    u.HasName("HmnPreRegisterPerson_U")
                )
            );
        }
    }
}
