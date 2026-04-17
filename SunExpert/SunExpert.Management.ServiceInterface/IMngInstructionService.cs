using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        #region MngInstruction
        MngInstructionCE MngInstructionCERecord(MngInstructionCE obj);
        DataTableAdapter MngInstructionCEByInstructorPagination(DataTableRequest dt);
        DataTableAdapter MngInstructionCEByAttendancePagination(DataTableRequest dt);
        MngInstruction MngInstructionInsert(MngInstruction ins, int usrCreate);
        MngInstruction MngInstructionUpdate(MngInstruction ins, int usrUpdate);
        #endregion

        #region Listado de Inducciones
        DataTableAdapter InstructionPagination(DataTableRequest dt);
        void MngInstructionInsertMassive(List<MngInstruction> ins, int usrCreate);
        MngInstruction MngInstruction_S(string PrsDocumentNumber, DateTime? InsDate, DateTime? xxInsDate);

        #endregion

        #region MngInstructionInstructor
        DataTableAdapter MngInstructionInstructorCEByInstructionPagination(DataTableRequest dt);
        MngInstructionInstructor MngInstructionInstructorInsert(MngInstructionInstructor iin, int usrCreate);
        MngInstructionInstructor MngInstructionInstructorUpdate(MngInstructionInstructor iin, int usrUpdate);
        #endregion

        #region MngInstructionAttendance
        DataTableAdapter MngInstructionAttendanceCEByInstructionPagination(DataTableRequest dt);
        List<MngInstructionCenterCostCE> GenCenterCost();
        List<MngInstructionAttendanceCE> MngInstructionAttendancePagination_L(int IinID, string PrsDocumentNumber, DateTime IasDate);
        List<MngInstructionAttendanceInductionCE> MngInstructionAttendancePagination_I(string PrsDocumentNumber, int type);
        MngInstructionAttendance MngInstructionAttendanceInsert(MngInstructionAttendance iin, int usrCreate);
        MngInstructionAttendance MngInstructionAttendanceUpdate(MngInstructionAttendance iin, int usrUpdate);
        #endregion

        #region Reportes
        DataTable MngInstructionAttendanceByInstructionReport(MngInstructionCE obj);
        DataTable MngInstructionByAttendanceReport(MngInstructionCE obj);
        DataTable MngInstructionByInstructorReport(MngInstructionCE obj);
        DataTable MngInstructionByWorkerReport(MngInstructionCE obj);
        #endregion
    }
}
