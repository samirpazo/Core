using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {


        #region Programming Storage

        #region Programming Storage - Paginated

        public DataTableAdapter TasProgrammingStorageMaquila_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasProgrammingStorageMaquila_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Programming Storage - Obtener Detalles
        public List<TasProgrammingStorageMaquilaDetailCE> TasProgrammingStorageMaquila_S(TasProgrammingStorageMaquilaFilter obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    var resul = uow.TechnicalAssistanceRepository.TasProgrammingStorageMaquila_S(obj);
                    return resul;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Programming Storage  - Grabar
        public TasProgrammingStorageMaquila TasProgrammingStorageMaquila_Save(TasProgrammingStorageMaquila obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    if(obj.PseID != 0)
                    {
                        List<TasProgrammingStorageMaquilaDetail> details = obj.TasProgrammingStorageMaquilaDetail;
                        obj.TasProgrammingStorageMaquilaDetail = null;
                        uow.TechnicalAssistanceRepository.Attach(obj);

                        if(details != null)
                        {
                            for (int i = 0; i < details.Count; i++)
                            {
                                details[i].PseID = obj.PseID;
                                uow.TechnicalAssistanceRepository.Attach(details[i]);
                            }
                        }

                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasProgrammingStorageMaquila>(obj);
                        
                    }
                    uow.SaveChangesTransaction();


                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return obj;
        }
        #endregion

        #region Programming Storage  - Duplicate
        public TasProgrammingStorageMaquila TasProgrammingStorageMaquila_Duplicate(TasProgrammingStorageMaquila obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    if(obj.PseID !=0)
                    {
                        uow.TechnicalAssistanceRepository.TasProgrammingStorageMaquila_Duplicate(obj);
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
        #endregion

        #region Programming Storage  - Delete
        public TasProgrammingStorageMaquila TasProgrammingStorageMaquila_D(TasProgrammingStorageMaquila obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    if(obj.PseID != 0)
                    {
                        uow.TechnicalAssistanceRepository.TasProgrammingStorageMaquila_D(obj);                    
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
        #endregion

        #endregion

        #region Reception Storage

        #region Reception Storage  - Recepcionar 
        public TasReceptionStorage TasReceptionStorageMaquila_Save(TasReceptionStorage obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                    
                try
                {
                    //if (obj.RseID != 0 && obj.PsdID != 0)
                    //{
                        if (obj.RseID != 0)
                        {
                            uow.TechnicalAssistanceRepository.Attach<TasReceptionStorage>(obj);
                        }
                        else
                        {
                            uow.TechnicalAssistanceRepository.Add<TasReceptionStorage>(obj);
                        }
                    //}
                    
                    uow.SaveChangesTransaction();


                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return obj;
        }
        #endregion

        #region Reception Storage - Paginated

        public DataTableAdapter TasReceptionStorageMaquila_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasReceptionStorageMaquila_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Reception Storage - Obtener Detalles
        public List<TasReceptionStorageDetailCE> TasReceptionStorageMaquila_S(TasProgrammingStorageMaquilaFilter obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    var resul = uow.TechnicalAssistanceRepository.TasReceptionStorageMaquila_S(obj);
                    return resul;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Reception Storage - Anular Item detalle
        public TasProgrammingStorageMaquilaDetail TasRceptionStorageMaquilaDetail_Anulate(TasProgrammingStorageMaquilaDetail obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.PsdID != 0)
                    {
                        uow.TechnicalAssistanceRepository.TasRceptionStorageMaquilaDetail_Anulate(obj);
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
        #endregion

        #endregion

        public TasProgrammingStorageMaquila_SaveDirect TasProgrammingStorageMaquila_SaveDirect(TasProgrammingStorageMaquila_SaveDirect obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {

                    uow.TechnicalAssistanceRepository.Add<TasProgrammingStorageMaquila_SaveDirect>(obj);

                    uow.SaveChangesTransaction();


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
