using System;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        #region Transport Config Coste

        #region Transport Config Coste - Paginated

        public DataTableAdapter TasTransportConfigCoste_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasTransportConfigCoste_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Transport Config Coste - Grabar
        public TasTransportCoste TasTransportConfigCoste_Save(TasTransportCoste obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.Tcc != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasTransportCoste>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasTransportCoste>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw new Exception("Registro ya existe");
                }
            }
            return obj;
        }
        #endregion

        #endregion
    }
}
