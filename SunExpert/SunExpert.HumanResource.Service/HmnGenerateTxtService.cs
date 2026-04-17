using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using System.Data;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public List<HmnGenerateTxtCE> HmnGenerateTxt_L(HmnGenerateTxtCE filter)
        {
            try
            {
                List<HmnGenerateTxtCE> list = new List<HmnGenerateTxtCE>();
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    list = uow.HumanResourceRepository.HmnGenerateTxt_L(filter);
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public DataTable HmnGenerateTxt_R(DataTableRequest dr)
        {

            DataTable list = new DataTable();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnGenerateTxt_R(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
    }
}
