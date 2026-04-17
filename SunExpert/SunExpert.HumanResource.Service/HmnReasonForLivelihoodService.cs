using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public HmnReasonForLivelihood HmnReasonForLivelihood_S(HmnReasonForLivelihood obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RflID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnReasonForLivelihood>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnReasonForLivelihood>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }

                return obj;
            }
        }
        public DataTableAdapter HmnReasonForLivelihood_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnReasonForLivelihood_P(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<HmnReasonForLivelihoodCE> HmnReasonForLivelihood_L(byte typeAdmonition)
        {
            var list = new List<HmnReasonForLivelihoodCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnReasonForLivelihood_L(typeAdmonition);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
    }
}
