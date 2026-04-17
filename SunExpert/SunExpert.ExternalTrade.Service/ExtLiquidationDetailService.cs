using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {
        public List<ExtLiquidationDetailCE> ExtLiquidationDetail_search(int ExlID)
        {
            List<ExtLiquidationDetailCE> list = new List<ExtLiquidationDetailCE>();

            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ExternalTradeRepository.ExtLiquidationDetail_search(ExlID);
                    return list;
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
            }
        }
    }
}
