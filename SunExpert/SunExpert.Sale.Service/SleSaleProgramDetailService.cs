using SunExpert.Logger;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {
        public List<SleSaleProgramDetailCE> SleSaleProgramDetail_L(int SpgID)
        {
            List<SleSaleProgramDetailCE> list = new List<SleSaleProgramDetailCE>();

            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.SaleRepository.SleSaleProgramDetail_L(SpgID);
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
