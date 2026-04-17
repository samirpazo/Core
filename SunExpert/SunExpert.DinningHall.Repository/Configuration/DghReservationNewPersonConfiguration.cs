using System.Data.Entity.ModelConfiguration;
using SunExpert.DinningHall.Domain.Entity;

namespace SunExpert.DinningHall.Repository.Configuration
{
    public class DghReservationNewPersonConfiguration : EntityTypeConfiguration<DghReservationNewPerson>
    {
        public DghReservationNewPersonConfiguration() : this("dbo")
        {

        }

        public DghReservationNewPersonConfiguration(string schema)
        {
            ToTable("DghReservationNewPerson", schema);
            HasKey(x => x.RnpID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.DghReservationNewPerson_I"))
                .Update(u => u.HasName("dbo.DghReservationNewPerson_U"))
            );
        }
    }
}
