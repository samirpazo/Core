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
        public DataTableAdapter HmnOccupationalGroup_P(DataTableRequest dtr)
        {

            DataTableAdapter dta = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnOccupationalGroup_P(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }

        public HmnOccupationalGroup HmnOccupationalGroup_S(HmnOccupationalGroup obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.OgrID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnOccupationalGroup>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnOccupationalGroup>(obj);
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
        public List<HmnOccupationalGroupCE> HmnOccupationalGroup_L()
        {

            List<HmnOccupationalGroupCE> dta = new List<HmnOccupationalGroupCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnOccupationalGroup_L();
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
