using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {


        #region Programming Storage

        #region Programming Storage - Paginated

        public DataTableAdapter TasProgrammingStorage_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasProgrammingStorage_P(dr);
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
        public List<TasProgrammingStorageDetailCE> TasProgrammingStorage_S(TasProgrammingStorageFilter obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    var resul = uow.TechnicalAssistanceRepository.TasProgrammingStorage_S(obj);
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
        public TasProgrammingStorage TasProgrammingStorage_Save(TasProgrammingStorage obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.PseID != 0)
                    {
                        List<TasProgrammingStorageDetail> details = obj.TasProgrammingStorageDetail;
                        obj.TasProgrammingStorageDetail = null;
                        uow.TechnicalAssistanceRepository.Attach(obj);

                        if (details != null)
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
                        uow.TechnicalAssistanceRepository.Add<TasProgrammingStorage>(obj);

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
        public TasProgrammingStorage TasProgrammingStorage_Duplicate(TasProgrammingStorage obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.PseID != 0)
                    {
                        uow.TechnicalAssistanceRepository.TasProgrammingStorage_Duplicate(obj);
                    }

                    //obj.TasProgrammingStorageDetail = null;

                    //List<TasProgrammingStorageDetail> lst = new List<TasProgrammingStorageDetail>();
                    //TasProgrammingStorageFilter filter = new TasProgrammingStorageFilter();
                    //filter.PseID = obj.PseID;

                    //var lstCE = TasProgrammingStorage_S(filter);

                    //obj.PseID = 0;
                    //uow.TechnicalAssistanceRepository.Add<TasProgrammingStorage>(obj); //Primero agregamos la Cabecera
                    //uow.SaveChanges();

                    //foreach (var item in lstCE.ToList())
                    //{

                    //    TasProgrammingStorageDetail simple = new TasProgrammingStorageDetail();

                    //    simple.PsdID = 0;
                    //    simple.PseID = obj.PseID;
                    //    simple.TypeCultive = item.TypeCultive;
                    //    simple.TypeLocation = item.TypeLocation;
                    //    simple.TypeCrop = item.TypeCrop;
                    //    simple.PsdQuantity = item.PsdQuantity;
                    //    simple.VrtID = item.VrtID;
                    //    simple.SecStatus = item.SecStatus;
                    //    simple.UsrCreateID = item.UsrCreateID;

                    //    lst.Add(simple);

                    //    uow.TechnicalAssistanceRepository.Add<TasProgrammingStorageDetail>(simple);
                    //    uow.SaveChanges();
                    //    simple = null;
                    //}

                    //obj.TasProgrammingStorageDetail = lst;
                    //obj.PseID = 0;

                    //if (obj.PseID != 0)
                    //{
                    //    uow.TechnicalAssistanceRepository.Add<List<TasProgrammingStorageDetail>>(lst);
                    //    uow.SaveChanges();
                    //}

                    //uow.SaveChangesTransaction();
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
        public TasProgrammingStorage TasProgrammingStorage_D(TasProgrammingStorage obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.PseID != 0)
                    {
                        uow.TechnicalAssistanceRepository.TasProgrammingStorage_D(obj);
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
        public TasReceptionStorage TasReceptionStorage_Save(TasReceptionStorage obj)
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

        public DataTableAdapter TasReceptionStorage_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasReceptionStorage_P(dr);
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
        public List<TasReceptionStorageDetailCE> TasReceptionStorage_S(TasProgrammingStorageFilter obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    var resul = uow.TechnicalAssistanceRepository.TasReceptionStorage_S(obj);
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
        public TasProgrammingStorageDetail TasRceptionStorageDetail_Anulate(TasProgrammingStorageDetail obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.PsdID != 0)
                    {
                        uow.TechnicalAssistanceRepository.TasRceptionStorageDetail_Anulate(obj);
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
    }
}
