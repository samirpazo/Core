using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Management.Domain;
using SunExpert.Management.Repository;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        #region MngInstruction
        public MngInstructionCE MngInstructionCERecord(MngInstructionCE obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.ManagementRepository.MngInstructionCERecord(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
        public DataTableAdapter MngInstructionCEByInstructorPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.MngInstructionCEByInstructorPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public DataTableAdapter MngInstructionCEByAttendancePagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.MngInstructionCEByAttendancePagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }




        public MngInstruction MngInstructionInsert(MngInstruction ins, int usrCreate)
        {
            ins.UsrCreateID = usrCreate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<MngInstruction>(ins);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return ins;
        }



        public MngInstruction MngInstructionUpdate(MngInstruction ins, int usrUpdate)
        {
            ins.UsrUpdateID = usrUpdate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<MngInstruction>(ins);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return ins;
        }
        #endregion

        #region Listado de Inducciones
        public DataTableAdapter InstructionPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.InstructionPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }

        public void MngInstructionInsertMassive(List<MngInstruction> ins, int usrCreate)
        {

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var instruction in ins)
                    {
                        if (instruction.InsID == 0)
                        {
                            uow.Add<MngInstruction>(instruction);
                        }
                        else
                        {
                            uow.Attach<MngInstruction>(instruction);
                        }
                    }
                    //uow.Add<MngInstruction>(ins);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        }

        public MngInstruction MngInstruction_S(string PrsDocumentNumber, DateTime? InsDate, DateTime? xxInsDate)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngInstruction_S(PrsDocumentNumber, InsDate, xxInsDate);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

        }



        #endregion

        #region MngInstructionInstructor
        public DataTableAdapter MngInstructionInstructorCEByInstructionPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.MngInstructionInstructorCEByInstructionPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public MngInstructionInstructor MngInstructionInstructorInsert(MngInstructionInstructor iin, int usrCreate)
        {
            iin.UsrCreateID = usrCreate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<MngInstructionInstructor>(iin);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return iin;
        }
        public MngInstructionInstructor MngInstructionInstructorUpdate(MngInstructionInstructor iin, int usrUpdate)
        {
            iin.UsrUpdateID = usrUpdate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<MngInstructionInstructor>(iin);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return iin;
        }
        #endregion

        #region MngInstructionAttendance
        public DataTableAdapter MngInstructionAttendanceCEByInstructionPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.MngInstructionAttendanceCEByInstructionPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public List<MngInstructionAttendanceCE> MngInstructionAttendancePagination_L(int IinID, string PrsDocumentNumber, DateTime IasDate)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngInstructionAttendancePagination_L(IinID, PrsDocumentNumber, IasDate);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<MngInstructionAttendanceInductionCE> MngInstructionAttendancePagination_I(string PrsDocumentNumber, int type)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngInstructionAttendancePagination_I(PrsDocumentNumber, type);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public MngInstructionAttendance MngInstructionAttendanceInsert(MngInstructionAttendance iin, int usrCreate)
        {
            iin.UsrCreateID = usrCreate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<MngInstructionAttendance>(iin);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return iin;
        }
        public MngInstructionAttendance MngInstructionAttendanceUpdate(MngInstructionAttendance iin, int usrUpdate)
        {
            iin.UsrUpdateID = usrUpdate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<MngInstructionAttendance>(iin);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return iin;
        }
        #endregion

        #region Report
        public DataTable MngInstructionByWorkerReport(MngInstructionCE obj)
        {

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngInstructionByWorkerReport(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTable MngInstructionAttendanceByInstructionReport(MngInstructionCE obj)
        {

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngInstructionAttendanceByInstructionReport(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTable MngInstructionByAttendanceReport(MngInstructionCE obj)
        {

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngInstructionByAttendanceReport(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTable MngInstructionByInstructorReport(MngInstructionCE obj)
        {

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngInstructionByInstructorReport(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion

        public List<MngInstructionCenterCostCE> GenCenterCost()
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.GenCenterCost();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
    }
}
