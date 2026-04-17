using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    internal sealed class MngRoomReservationConfiguration : EntityTypeConfiguration<MngRoomReservation>
    {
        public MngRoomReservationConfiguration() : this("dbo") { }
        public MngRoomReservationConfiguration(string schema)
        {
            ToTable("MngRoomReservation", schema);
            HasKey(x => x.RsvID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.MngRoomReservation_I")
                )
            .Update(u =>
                u.HasName("dbo.MngRoomReservation_U")
                ));
        }
    }
}
