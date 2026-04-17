using System;
using System.Collections.Generic;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public List<GenPersonZonCE> GenPersonZon_List(string Search)
        {
            List<GenPersonZonCE> dta = new List<GenPersonZonCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPersonZon_List(Search);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }

        public List<GenPersonSubZon> GenPersonSubZon_List(int PszZonID)
        {
            List<GenPersonSubZon> dta = new List<GenPersonSubZon>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPersonSubZon_List(PszZonID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
    }
}
