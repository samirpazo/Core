namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingWorkStationRolesDetail
    {
        public int SrdID { get; set; }
        public int WsrID { get; set; }
        public string SrdDescription { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public virtual FrzPackingWorkStationRoles FrzPackingWorkStationRoles { get; set; }
    }
}
