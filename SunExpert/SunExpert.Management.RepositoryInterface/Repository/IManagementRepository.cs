using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;
using SunExpert.Management.Domain.Filter;

namespace SunExpert.Management.RepositoryInterface
{
    public partial interface IManagementRepository : IRepositoryDev
    {
        #region MngInstruction
        MngInstructionCE MngInstructionCERecord(MngInstructionCE obj);
        DataTableAdapter MngInstructionCEByInstructorPagination(DataTableRequest dt);
        DataTableAdapter MngInstructionCEByAttendancePagination(DataTableRequest dt);
        #endregion

        #region Listado de Inducciones
        DataTableAdapter InstructionPagination(DataTableRequest dt);
        MngInstruction MngInstruction_S(string PrsDocumentNumber, DateTime? InsDate, DateTime? xxInsDate);
        #endregion

        #region Reporte
        DataTable MngInstructionByWorkerReport(MngInstructionCE obj);
        DataTable MngAccessHistoryReport(MngAccessHistoryCE obj);
        DataTable MngInstructionAttendanceByInstructionReport(MngInstructionCE obj);
        DataTable MngInstructionByAttendanceReport(MngInstructionCE obj);
        DataTable MngInstructionByInstructorReport(MngInstructionCE obj);
        #endregion

        #region MngInstructionInstructor
        DataTableAdapter MngInstructionInstructorCEByInstructionPagination(DataTableRequest dt);
        #endregion

        #region MngInstructionAttendance
        DataTableAdapter MngInstructionAttendanceCEByInstructionPagination(DataTableRequest dt);
        List<MngInstructionCenterCostCE> GenCenterCost();
        List<MngInstructionAttendanceCE> MngInstructionAttendancePagination_L(int IinID, string PrsDocumentNumber, DateTime IasDate);
        List<MngInstructionAttendanceInductionCE> MngInstructionAttendancePagination_I(string PrsDocumentNumber, int type);
        #endregion

        #region MngInstructionSubject
        DataTableAdapter MngInstructionSubjectByPagination(DataTableRequest dt);
        List<MngInstructionSubjectCE> MngInstructionSubjectByList(MngInstructionSubjectCE obj);
        #endregion

        #region MngAccessHistory
        MngAccessHistoryCE MngAccessHistoryByPerson(MngAccessHistoryCE obj);

        #endregion

        #region MngAttendanceDevice

        List<MngAttendanceDeviceCE> MngAttendanceDeviceCEByList(MngAttendanceDeviceCE obj);
        #endregion

        #region MngVehicle
        MngVehicleCE MngVehicleCERecord(MngVehicleCE obj);
        DataTableAdapter MngVehicleCEPagination(DataTableRequest dt);
        List<MngVehicleCE> MngVehicleCEList(MngVehicleCE obj);
        DataTable MngVehicle_R(MngVehicleCE obj);
        MngVehicleCE MngVehicleCE_searchVehPlate(MngVehicleCE obj);
        #endregion


        #region MngProgrammingVehicle
        MngProgrammingVehicleCE MngProgrammingVehicleCERecord(MngProgrammingVehicleCE obj);
        DataTableAdapter MngProgrammingVehicleCEPagination(DataTableRequest dt);
        DataTableAdapter MngProgrammingVehicleCEControlPagination(DataTableRequest dt);
        DataTable MngProgrammingVehicleCEReport(MngProgrammingVehicleCE obj);
        #endregion

        #region MngFuelVoucher
        MngFuelVoucherCE MngFuelVoucherCERecord(MngFuelVoucherCE obj);
        DataTableAdapter MngFuelVoucherCEPagination(DataTableRequest dt);
        #endregion

        #region MngDetraction
        MngOperationCE MngDetractionCE_Validation(int DocumentNumber, int Operation);
        #endregion

        #region Monitoreo de Buss

        #region Paginacion
        DataTableAdapter MngMonitoringBus_P(DataTableRequest dt);
        DataTableAdapter MngMonitoringBus_BusStop_P(DataTableRequest dt);
        #endregion
        bool MngMonitoringBus_BusStops_Create(MngMonitoringBusStops obj);
        bool MngMonitoringBus_BusStops_Update(MngMonitoringBusStops obj);
        bool MngMonitoringBus_BusStops_Delete(MngMonitoringBusStops obj);
        List<MngBusRoute> MngBusRoutes_List(int BscID);
        int MngBusRoutes_Create(MngBusRoute obj);
        bool MngBusRoutes_Update(MngBusRoute obj);
        bool MngBusRoutes_Delete(MngBusRoute obj);
        List<MngBusRouteStopCE> MngBusRoutes_RouteStopList(int RotID);
        bool MngBusRoutes_BusRouteStopCreate(MngBusRouteStop obj);
        bool MngBusRoutes_BusRouteStopUpdate(MngBusRouteStop obj);
        bool MngBusRoutes_BusRouteStopDelete(MngBusRouteStop obj);
        bool MngBusRoutes_BusRouteStopReorder(MngBusRoute obj);
        bool MngBusRoutes_BusRouteStopTime(MngBusRouteStop obj);

        #region MngBusDriver
        List<MngBusDriverCE> MngBusDriver_List(int BscID);
        bool MngBusDriver_Save(MngBusDriver obj);
        bool MngBusDriver_Move(BusDriverMove obj);
        bool MngBusDriver_Delete(MngBusDriver obj);
        #endregion

        #region Buscar por dni del conductor
        MngMonitoringBusCE MngMonitoringBus_Search(MngMonitoringBusCE obj);
        #endregion

        #region Listar
        List<MngMonitoringBusCE> MngMonitoringBus_L();
        #endregion

        #endregion

        #region MngParkingPermit        
        DataTableAdapter MngParkingPermitPagination(DataTableRequest dt);

        MngParkingPermitCE ValidateAccess(MngParkingPermitCE dt);
        MngParkingPermitCE MngParkingPermit_Document(MngParkingPermitCE dt);
        #endregion

        #region MngParkingPermitRegister        
        DataTableAdapter MngParkingPermitRegister_P(DataTableRequest dt);

        DataTable ReportPDF(MngParkingPermitRegisterCE obj);
        #endregion

        #region archivist
        DataTableAdapter Archivist_P(DataTableRequest obj);

        List<MngArchivistCE> Archivist_SaveCabecera(MngArchivistFilter obj);
        List<MngArchivistDetailCE> Archivist_SaveDetail(MngArchivistDetailFilter obj);
        List<MngArchivistDetailCE> Archivist_updateStatuDetail(MngArchivistDetailFilter obj);
        List<MngArchivistDetailCE> Archivist_uploadSap(MngOpdnFilter obj);
        List<MngArchivistDetailCE> Archivist_DetailByMrcID(MngArchivistDetailFilter obj);
        #endregion

        #region
        DataTableAdapter MngAuthExitEquip_P(DataTableRequest obj);
        #endregion
        List<MngAuthorizedExitEquipmentCE> MngAuthExitEquip_List(MngAuthorizedExitEquipmentCE obj);
        List<MngAuthorizedExitEquipmentCE> MngAuthExitEquip_ListPDF(MngAuthorizedExitEquipmentCE obj);

        #region MngRoomReservation
        DataTableAdapter MngRoomReservation_P(DataTableRequest dt);
        List<MngRoomReservationCE> MngRoomReservation_L(MngRoomReservationCE obj);
        #endregion

    }
}
