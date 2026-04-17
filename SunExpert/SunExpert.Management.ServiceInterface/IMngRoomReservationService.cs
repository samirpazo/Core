using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        DataTableAdapter MngRoomReservation_P(DataTableRequest obj);
        MngRoomReservation MngRoomReservation_Save(MngRoomReservation obj);
        List<MngRoomReservationCE> MngRoomReservation_L(MngRoomReservationCE obj);
    }
}
