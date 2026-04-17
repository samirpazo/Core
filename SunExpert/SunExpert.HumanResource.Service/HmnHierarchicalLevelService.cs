using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnHierarchicalLevel_P(DataTableRequest dtr)
        {

            DataTableAdapter dta = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnHierarchicalLevel_P(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }

        public HmnHierarchicalLevel HmnHierarchicalLevel_S(HmnHierarchicalLevel obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.HlvID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnHierarchicalLevel>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnHierarchicalLevel>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }
        public List<HmnHierarchicalLevelCE> HmnHierarchicalLevel_L() {

            List<HmnHierarchicalLevelCE> list = new List<HmnHierarchicalLevelCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnHierarchicalLevel_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
    
        //public HmnHierarchicalLevel HmnHierarchicalLevel_GetByID(int HlvID)
        //{
        //    HmnHierarchicalLevel obj = null;
        //    using (IHumanResourceUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {
        //            obj = uow.HumanResourceRepository.HmnHierarchicalLevel_GetByID(HlvID);
        //        }
        //        catch (Exception ex)
        //        {
        //            LogHelper.Log(LogTarget.File, ex);
        //            throw ex.GetBaseException();
        //        }
        //        return obj;
        //    }
        //}

    }
}
