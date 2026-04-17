using System;
using System.Collections.Generic;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Service
{
    public partial class DinningHallService
    {
        public DataTableAdapter DghBalanceDinningRoom_P(DataTableRequest dtr)
        {
            try
            {
                using (IDinningHallUoW uow = GetUoWInstance())
                {
                    var answer = uow.DinningHallRepository.DghBalanceDinningRoom_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
