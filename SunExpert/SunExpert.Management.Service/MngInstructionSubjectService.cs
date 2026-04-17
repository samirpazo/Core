using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Repository;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        public DataTableAdapter MngInstructionSubjectByPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.MngInstructionSubjectByPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }

        public MngInstructionSubject MngInstructionSubjectInsert(MngInstructionSubject iss, int usrCreate)
        {
            iss.UsrCreateID = usrCreate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<MngInstructionSubject>(iss);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return iss;
        }

        public MngInstructionSubject MngInstructionSubjectUpdate(MngInstructionSubject iss, int usrUpdate)
        {
            iss.UsrUpdateID = usrUpdate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<MngInstructionSubject>(iss);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return iss;
        }
        public List<MngInstructionSubjectCE> MngInstructionSubjectByList(MngInstructionSubjectCE obj)
        {
            List<MngInstructionSubjectCE> dta = new List<MngInstructionSubjectCE>();
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.MngInstructionSubjectByList(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
    }
}
