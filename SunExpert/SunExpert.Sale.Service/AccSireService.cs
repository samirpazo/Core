using SunExpert.Logger;
using SunExpert.Sale.Domain.Filter;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;
using System.Data;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {
        #region SIRE
        public DataTable AccSire_List(AccSireFilter fil)
        {
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SaleRepository.AccSire_List(fil);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
    }
}
