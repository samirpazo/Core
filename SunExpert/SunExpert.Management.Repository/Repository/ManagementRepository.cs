using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;
using SunExpert.Management.Domain.Filter;
using SunExpert.Management.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.Management.Repository
{
    public class ManagementRepository : RepositoryDev, IManagementRepository
    {
        #region Variables
        protected ManagementContext _DbContext;
        #endregion

        #region Constructor
        public ManagementRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (ManagementContext)context;
        }
        #endregion

        #region MngInstruction
        public MngInstructionCE MngInstructionCERecord(MngInstructionCE obj)
        {
            return _DbContext.MngInstructionCERecord(obj);
        }
        public DataTableAdapter MngInstructionCEByInstructorPagination(DataTableRequest dt)
        {
            return _DbContext.MngInstructionCEByInstructorPagination(dt);
        }
        public DataTableAdapter MngInstructionCEByAttendancePagination(DataTableRequest dt)
        {
            return _DbContext.MngInstructionCEByAttendancePagination(dt);
        }
        #endregion

        #region Listado de Inducciones
        public DataTableAdapter InstructionPagination(DataTableRequest dt)
        {
            return _DbContext.InstructionPagination(dt);
        }

        public MngInstruction MngInstruction_S(string PrsDocumentNumber, DateTime? InsDate, DateTime? xxInsDate)
        {
            return _DbContext.MngInstruction_S(PrsDocumentNumber, InsDate, xxInsDate);
        }
        #endregion

        #region Reporte
        public DataTable MngInstructionByWorkerReport(MngInstructionCE obj)
        {

            return _DbContext.MngInstructionByWorkerReport(obj);
        }
        public DataTable MngInstructionAttendanceByInstructionReport(MngInstructionCE obj)
        {

            return _DbContext.MngInstructionAttendanceByInstructionReport(obj);
        }
        public DataTable MngInstructionByAttendanceReport(MngInstructionCE obj)
        {

            return _DbContext.MngInstructionByAttendanceReport(obj);
        }
        public DataTable MngInstructionByInstructorReport(MngInstructionCE obj)
        {

            return _DbContext.MngInstructionByInstructorReport(obj);
        }
        #endregion

        #region MngInstructionInstructor
        public DataTableAdapter MngInstructionInstructorCEByInstructionPagination(DataTableRequest dt)
        {
            return _DbContext.MngInstructionInstructorCEByInstructionPagination(dt);
        }
        #endregion

        #region MngInstructionAttendance
        public DataTableAdapter MngInstructionAttendanceCEByInstructionPagination(DataTableRequest dt)
        {
            return _DbContext.MngInstructionAttendanceCEByInstructionPagination(dt);
        }

        public List<MngInstructionCenterCostCE> GenCenterCost()
        {
            return _DbContext.GenCenterCost();
        }

        public List<MngInstructionAttendanceCE> MngInstructionAttendancePagination_L(int IinID, string PrsDocumentNumber, DateTime IasDate)
        {
            return _DbContext.MngInstructionAttendancePagination_L(IinID, PrsDocumentNumber, IasDate);
        }
        public List<MngInstructionAttendanceInductionCE> MngInstructionAttendancePagination_I(string PrsDocumentNumber, int type)
        {
            return _DbContext.MngInstructionAttendancePagination_I(PrsDocumentNumber, type);
        }
        #endregion

        #region MngInstructionSubject
        public DataTableAdapter MngInstructionSubjectByPagination(DataTableRequest dt)
        {
            return _DbContext.MngInstructionSubjectByPagination(dt);
        }
        public List<MngInstructionSubjectCE> MngInstructionSubjectByList(MngInstructionSubjectCE obj)
        {
            return _DbContext.MngInstructionSubjectByList(obj);
        }
        #endregion

        #region MngAccessHistory

        public MngAccessHistoryCE MngAccessHistoryByPerson(MngAccessHistoryCE obj)
        {
            return _DbContext.MngAccessHistoryByPerson(obj);
        }
        public DataTable MngAccessHistoryReport(MngAccessHistoryCE obj)
        {
            return _DbContext.MngAccessHistoryReport(obj);
        }
        #endregion

        #region MngAttendanceDevice

        public List<MngAttendanceDeviceCE> MngAttendanceDeviceCEByList(MngAttendanceDeviceCE obj)
        {
            return _DbContext.MngAttendanceDeviceCEByList(obj);
        }
        #endregion

        #region MngVehicle
        public MngVehicleCE MngVehicleCERecord(MngVehicleCE obj)
        {
            return _DbContext.MngVehicleCERecord(obj);
        }
        public DataTableAdapter MngVehicleCEPagination(DataTableRequest dt)
        {
            return _DbContext.MngVehicleCEPagination(dt);
        }
        public List<MngVehicleCE> MngVehicleCEList(MngVehicleCE obj)
        {
            return _DbContext.MngVehicleCEList(obj);
        }

        public DataTable MngVehicle_R(MngVehicleCE dt)
        {
            return _DbContext.MngVehicle_R(dt);
        }

        public MngVehicleCE MngVehicleCE_searchVehPlate(MngVehicleCE obj)
        {
            return _DbContext.MngVehicleCE_searchVehPlate(obj);
        }
        #endregion

        #region MngProgrammingVehicle
        public MngProgrammingVehicleCE MngProgrammingVehicleCERecord(MngProgrammingVehicleCE obj)
        {
            return _DbContext.MngProgrammingVehicleCERecord(obj);
        }
        public DataTableAdapter MngProgrammingVehicleCEPagination(DataTableRequest dt)
        {
            return _DbContext.MngProgrammingVehicleCEPagination(dt);
        }
        public DataTableAdapter MngProgrammingVehicleCEControlPagination(DataTableRequest dt)
        {
            return _DbContext.MngProgrammingVehicleCEControlPagination(dt);
        }

        public DataTable MngProgrammingVehicleCEReport(MngProgrammingVehicleCE obj)
        {
            return _DbContext.MngProgrammingVehicleCEReport(obj);
        }
        #endregion

        #region MngFuelVoucher
        public MngFuelVoucherCE MngFuelVoucherCERecord(MngFuelVoucherCE obj)
        {
            return _DbContext.MngFuelVoucherCERecord(obj);
        }
        public DataTableAdapter MngFuelVoucherCEPagination(DataTableRequest dt)
        {
            return _DbContext.MngFuelVoucherCEPagination(dt);
        }

        #endregion

        #region MngDetration
        public MngOperationCE MngDetractionCE_Validation(int DocumentNumber, int operation)
        {
            return _DbContext.MngDetractionCE_Validation(DocumentNumber, operation);
        }

        #endregion


        #region Monitoreo de bus

        #region Paginación
        public DataTableAdapter MngMonitoringBus_P(DataTableRequest dt)
        {
            return _DbContext.MngMonitoringBus_P(dt);

        }
        public DataTableAdapter MngMonitoringBus_BusStop_P(DataTableRequest dt)
        {
            return _DbContext.MngMonitoringBus_BusStop_P(dt);
        }
        #endregion

        public bool MngMonitoringBus_BusStops_Create(MngMonitoringBusStops obj)
        {
            return _DbContext.MngMonitoringBus_BusStops_Create(obj);
        }

        public bool MngMonitoringBus_BusStops_Update(MngMonitoringBusStops obj)
        {
            return _DbContext.MngMonitoringBus_BusStops_Update(obj);
        }
        public bool MngMonitoringBus_BusStops_Delete(MngMonitoringBusStops obj)
        {
            return _DbContext.MngMonitoringBus_BusStops_Delete(obj);
        }
        public List<MngBusRoute> MngBusRoutes_List(int BscID)
        {
            return _DbContext.MngBusRoutes_List(BscID);
        }
        public int MngBusRoutes_Create(MngBusRoute obj)
        {
            return _DbContext.MngBusRoutes_Create(obj);
        }
        public bool MngBusRoutes_Update(MngBusRoute obj)
        {
            return _DbContext.MngBusRoutes_Update(obj);
        }
        public bool MngBusRoutes_Delete(MngBusRoute obj)
        {
            return _DbContext.MngBusRoutes_Delete(obj);
        }
        public List<MngBusRouteStopCE> MngBusRoutes_RouteStopList(int RotID)
        {
            return _DbContext.MngBusRoutes_RouteStopList(RotID);
        }
        public bool MngBusRoutes_BusRouteStopCreate(MngBusRouteStop obj)
        {
            return _DbContext.MngBusRoutes_BusRouteStopCreate(obj);
        }
        public bool MngBusRoutes_BusRouteStopUpdate(MngBusRouteStop obj)
        {
            return _DbContext.MngBusRoutes_BusRouteStopUpdate(obj);
        }
        public bool MngBusRoutes_BusRouteStopDelete(MngBusRouteStop obj)
        {
            return _DbContext.MngBusRoutes_BusRouteStopDelete(obj);
        }
        public bool MngBusRoutes_BusRouteStopReorder(MngBusRoute obj)
        {
            return _DbContext.MngBusRoutes_BusRouteStopReorder(obj);
        }
        public bool MngBusRoutes_BusRouteStopTime(MngBusRouteStop obj)
        {
            return _DbContext.MngBusRoutes_BusRouteStopTime(obj);
        }

        #region MngBusDriver
        public List<MngBusDriverCE> MngBusDriver_List(int BscID)
        {
            return _DbContext.MngBusDriver_List(BscID);
        }
        public bool MngBusDriver_Save(MngBusDriver obj)
        {
            return _DbContext.MngBusDriver_Save(obj);
        }
        public bool MngBusDriver_Move(BusDriverMove obj)
        {
            return _DbContext.MngBusDriver_Move(obj);
        }
        public bool MngBusDriver_Delete(MngBusDriver obj)
        {
            return _DbContext.MngBusDriver_Delete(obj);
        }
        #endregion

        #region Buscar por dni del conductor
        public MngMonitoringBusCE MngMonitoringBus_Search(MngMonitoringBusCE obj)
        {
            return _DbContext.MngMonitoringBus_Search(obj);
        }
        #endregion

        #region Listar
        public List<MngMonitoringBusCE> MngMonitoringBus_L()
        {
            return _DbContext.MngMonitoringBus_L();
        }
        #endregion

        #endregion

        #region MngParkingPermit
        public DataTableAdapter MngParkingPermitPagination(DataTableRequest dt)
        {
            return _DbContext.MngParkingPermitPagination(dt);
        }

        public MngParkingPermitCE ValidateAccess(MngParkingPermitCE dt)
        {
            return _DbContext.ValidateAccess(dt);
        }

        public MngParkingPermitCE MngParkingPermit_Document(MngParkingPermitCE dt)
        {
            return _DbContext.MngParkingPermit_Document(dt);
        }
        #endregion

        #region MngParkingPermitRegister
        public DataTableAdapter MngParkingPermitRegister_P(DataTableRequest dt)
        {
            return _DbContext.MngParkingPermitRegister_P(dt);
        }

        public DataTable ReportPDF(MngParkingPermitRegisterCE obj)
        {
            return _DbContext.ReportPDF(obj);
        }
        #endregion

        #region MngArchivist
        public DataTableAdapter Archivist_P(DataTableRequest dt)
        {
            return _DbContext.Archivist_P(dt);
        }
        public List<MngArchivistCE> Archivist_SaveCabecera(MngArchivistFilter obj)
        {
            return _DbContext.Archivist_SaveCabecera(obj);
        }
        public List<MngArchivistDetailCE> Archivist_SaveDetail(MngArchivistDetailFilter obj)
        {
            return _DbContext.Archivist_SaveDetail(obj);
        }
        public List<MngArchivistDetailCE> Archivist_updateStatuDetail(MngArchivistDetailFilter obj)
        {
            return _DbContext.Archivist_updateStatuDetail(obj);
        }
        public List<MngArchivistDetailCE> Archivist_uploadSap(MngOpdnFilter obj)
        {
            return _DbContext.Archivist_uploadSap(obj);
        }
        public List<MngArchivistDetailCE> Archivist_DetailByMrcID(MngArchivistDetailFilter obj)
        {
            return _DbContext.Archivist_DetailByMrcID(obj);
        }


        #endregion
        #region

        public DataTableAdapter MngAuthExitEquip_P(DataTableRequest dt)
        {
            return _DbContext.MngAuthExitEquip_P(dt);
        }
        #endregion
        public List<MngAuthorizedExitEquipmentCE> MngAuthExitEquip_List(MngAuthorizedExitEquipmentCE obj)
        {
            return _DbContext.MngAuthExitEquip_List(obj);
        }
        public List<MngAuthorizedExitEquipmentCE> MngAuthExitEquip_ListPDF(MngAuthorizedExitEquipmentCE obj)
        {
            return _DbContext.MngAuthExitEquip_ListPDF(obj);
        }

        #region MngRoomReservation
        public DataTableAdapter MngRoomReservation_P(DataTableRequest dt)
        {
            return _DbContext.MngRoomReservation_P(dt);
        }

        public List<MngRoomReservationCE> MngRoomReservation_L(MngRoomReservationCE obj)
        {
            return _DbContext.MngRoomReservation_L(obj);
        }
        #endregion
    }
}
