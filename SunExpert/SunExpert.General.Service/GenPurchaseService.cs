using System;
using SunExpert.General.Domain;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {

        public GenPurchase GenPurchase_Save(GenPurchase obj, int usr)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PcsID == 0)
                    {
                        obj.UsrCreateID = usr;
                        uow.Add<GenPurchase>(obj);
                        uow.SaveChangesTransaction();
                    }
                    else
                    {
                        obj.UsrCreateID = usr;
                        uow.Attach<GenPurchase>(obj);
                        uow.SaveChangesTransaction();
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }

        #region OrdenCompra
        public DataTableAdapter GenPurchase_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenPurchase_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        #endregion
    }
}
