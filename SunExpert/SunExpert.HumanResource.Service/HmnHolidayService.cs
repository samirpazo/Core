
using System;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnHoliday_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    var abp = uow.HumanResourceRepository.HmnHoliday_P(dt);
                    return abp;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public HmnHoliday HmnHoliday_S(HmnHoliday obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.HldId != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnHoliday>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnHoliday>(obj);
                    }
                    uow.SaveChangesTransaction();
                    return obj;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public DataTable HmnHoliday_assign(DataTable WkrIDs,DateTime date,decimal hoursQuantity, int requestID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnHoliday_assign(WkrIDs,date,hoursQuantity, requestID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        //public List<HmnPositionCE> HmnPosition_List(HmnPositionFilter obj)
        //{
        //    using (IHumanResourceUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {
        //            return uow.HumanResourceRepository.HmnPosition_List(obj);
        //        }
        //        catch (Exception ex)
        //        {
        //            LogHelper.Log(LogTarget.File, ex);
        //            throw;
        //        }
        //    }

        //}
    }
}
