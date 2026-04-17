using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnDangerSST_P(DataTableRequest dtr)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnDangerSST_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public HmnDangerSST HmnDangerSST_S(HmnDangerSST obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DgsID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnDangerSST>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnDangerSST>(obj);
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

        public DataTableAdapter HmnDangerSSTDetail_P(DataTableRequest dtr)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnDangerSSTDetail_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public HmnDangerSSTDetail HmnDangerSSTDetail_S(HmnDangerSSTDetail obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DgsID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnDangerSSTDetail>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnDangerSSTDetail>(obj);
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
        public DataTableAdapter HmnDangerSSTRecommendation_P(DataTableRequest dtr)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnDangerSSTRecommendation_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public HmnDangerSSTRecommendation HmnDangerSSTRecommendation_S(HmnDangerSSTRecommendation obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DsrID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnDangerSSTRecommendation>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnDangerSSTRecommendation>(obj);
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

        public HmnDangerSSTDataCE HmnDangerSST_L(HmnDangerSSTDataCE obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnDangerSST_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        public HmnDangerSST HmnDangerSST_Duplicate(HmnDangerSST obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.DgsID != 0)
                    {
                        uow.HumanResourceRepository.HmnDangerSST_Duplicate(obj);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return obj;
        }
    }
}
