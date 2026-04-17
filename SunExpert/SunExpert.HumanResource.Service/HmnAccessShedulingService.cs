using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public int HmnAccessSchedulingSave(List<HmnAccessScheduling> obj, int usr)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.Count >= 1)
                        if (obj[0].AcsID == 0)
                        {
                            for (int i = 0; i < obj.Count; i++) obj[i].UsrCreateID = usr;
                            uow.Add<HmnAccessScheduling>(obj);
                            uow.SaveChangesTransaction();
                        }
                        else
                        {
                            for (int i = 0; i < obj.Count; i++) obj[i].UsrUpdateID = usr;
                            uow.Attach<HmnAccessScheduling>(obj);
                            uow.SaveChangesTransaction();
                        }
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return 1;
        }
        public int HmnAccessSchedulingSaveEdit(HmnAccessScheduling obj, int usr)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                uow.Attach<HmnAccessScheduling>(obj);
                uow.SaveChangesTransaction();
                return 1;
            }

        }
        public DataTableAdapter HmnAccessSchedulingPagination(DataTableRequest dtr, HmnAccessSchedulingCE filter)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnAccessSchedulingPagination(dtr, filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public DataTable HmnAccessSchedulingReport(DataTableRequest dtr, HmnAccessSchedulingCE filter)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnAccessSchedulingReport(dtr, filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
