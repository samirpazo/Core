using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {

        #region Transport KmZon

        #region Transport KmZon - Paginated

        public DataTableAdapter TasTransportZonKm_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasTransportZonKm_P(dr);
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

        #region Transport KmZon - Grabar
        public TasTransportZonKm TasTransportZonKm_Save(TasTransportZonKm obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.TrzID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasTransportZonKm>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasTransportZonKm>(obj);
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

        #endregion

        #region Transport Price

        #region Transport Price - Cargar Zonas
        public List<TasTransportPriceZonCE> TasTransportPriceZon_S()
        {
            List<TasTransportPriceZonCE> list = new List<TasTransportPriceZonCE>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasTransportPriceZon_S();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Transport Price - Cargar Vehicle
        public List<TasTransportPriceVehicleCE> TasTransportPriceVehicle_S()
        {
            List<TasTransportPriceVehicleCE> list = new List<TasTransportPriceVehicleCE>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasTransportPriceVehicle_S();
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

        #region Transport Price - Cargar Parameters
        public List<TasTransportPriceParametersCE> TasTransportPriceParameters_S(TasTransportPriceFilter obj)
        {
            List<TasTransportPriceParametersCE> list = new List<TasTransportPriceParametersCE>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasTransportPriceParameters_S(obj);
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

        #region Transport Price - Obtener Capacidad de vehiclo
        public int TranportPriceGetCapacity(int? cVehiID)
        {

            try
            {
                List<TasTransportPriceVehicleCE> obj = new List<TasTransportPriceVehicleCE>();
                obj = TasTransportPriceVehicle_S();

                TasTransportPriceVehicleCE resul = new TasTransportPriceVehicleCE();
                resul = obj.Where(x => x.cCodeVeh == cVehiID).FirstOrDefault();

                if (resul != null)
                {
                    return (int)resul.cCapacity;
                }
                else
                {
                    return 0;
                }


            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        #endregion

        #region Transport Price - Paginated

        public DataTableAdapter TasTransportPrice_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasTransportPrice_P(dr);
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

        #region Transport Price - ExistsByZonAndCultive

        public int TasTransportPriceValidated(string cZonID, int cCultiveID)
        {
            int resul = 0;
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    resul = uow.TechnicalAssistanceRepository.TasTransportPriceValidated(cZonID, cCultiveID);
                }
                catch (Exception ex)
                {
                    throw;
                    LogHelper.Log(LogTarget.File, ex);
                }
            }

            return resul;
        }
        #endregion

        #region Transport Price - Grabar
        public TasTransportPrice TasTransportPrice_Save(TasTransportPrice obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TrpID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasTransportPrice>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasTransportPrice>(obj);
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

        #endregion

        #region Transport Payment

        #region Transport Payment - Paginated

        public DataTableAdapter TasTransportPayment_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasTransportPayment_P(dr);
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

        #region Transport Payment - Cargar Area
        public List<TasTransportAreCE> TasTransportPaymentAre_S()
        {
            List<TasTransportAreCE> list = new List<TasTransportAreCE>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasTransportPaymentAre_S();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Transport Payment - Calcular Pago

        public List<TasTransportPaymentGetPriceCE> TasTransportPaymentGetPrice(string cZonID, string cCultiveID, int cCapacity)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    var resul = uow.TechnicalAssistanceRepository.TasTransportPaymentGetPrice(cZonID, cCultiveID, cCapacity);
                    return resul;
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }

        }

        #endregion

        #region Transport Payment - Obtener Linea de Negocio
        public TasTransportPaymentBusinessLineCE TasTransportBusinessLine_S(int cCosteID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    var resul = uow.TechnicalAssistanceRepository.TasTransportBusinessLine_S(cCosteID);
                    return resul;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion

        #region Transport Payment - Grabar
        public TasTransportPayment TasTransportPayment_Save(TasTransportPayment obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    //bool continua = true;
                    //List<TasTransportPayment> objNew = new List<TasTransportPayment>();

                    //foreach (var item in obj.ToList())
                    //{

                    //    var GetPriceAll = TasTransportPaymentGetPrice(item.cZonID, item.cCultiveID, item.cCapacity);
                    //    var BusinessLine = TasTransportBusinessLine_S(item.cCosteID);


                    //    if (BusinessLine == null)
                    //    {
                    //        throw new Exception("No existe Linea de Negocio");
                    //    }

                    //    if (GetPriceAll.Count == 0)
                    //    {
                    //        int position = obj.IndexOf(item);
                    //        obj.RemoveAt(position);
                    //        continua = false;

                    //    }else{ continua = true; }

                    //    if (continua == true)
                    //    {
                    //        var GetPriceOne = GetPriceAll.ElementAt(0);
                    //        item.cBusinessLineID = BusinessLine.cBusinessLineID;
                    //        item.cCodeAccountID = BusinessLine.cCodeAccountID;
                    //        item.cCostCenterID = BusinessLine.cCostCenterID;

                    //        item.cCostPerTrip = (float)GetPriceOne.cPrice; //Costo por Viaje
                    //        item.cAdditionalCost = (float)(item.JabasAditional * GetPriceOne.cPriceAditional); //Costo Adicional
                    //        item.cTotalCharged = (float)(item.cCostPerTrip + item.cAdditionalCost); //Total Facturado
                    //        item.cWIWithoutIGV = (float)(item.cTotalCharged / GetPriceOne.cPriceIGV); //Costo sin IGV

                    //        //Costo Estimado
                    //        item.cCostPerBag = item.cWIWithoutIGV / item.TotalHarvestedJabas; //Costo por Jaba
                    //        item.cCostPerKilo = item.cCostPerBag / (float)GetPriceOne.cSolesKG; //Costo por Kilo Soles
                    //        item.cCostPerKiloDolar = item.cCostPerKilo / (float)GetPriceOne.cDolarKG; //Costo Por Kilo Dolares

                    //        //Costo Real
                    //        item.cKgReceived = item.TotalHarvestedJabas * (float)GetPriceOne.cSolesKG; //KG Recepcionados
                    //        item.AverageKg = item.cKgReceived / item.TotalHarvestedJabas;  //KG Promedio
                    //        item.cCostPerKiloReal = item.cWIWithoutIGV / item.cKgReceived; //Costo por Kilo Soles
                    //        item.cCostPerKiloDolarReal = item.cCostPerKiloReal * (float)GetPriceOne.cDolarKG;

                    //        objNew.Add(item);
                    //    }
                    //}
                    if (obj.PymID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasTransportPayment>(obj);

                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasTransportPayment>(obj);
                    }

                    uow.SaveChangesTransaction();



                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return obj;
        }
        #endregion

        #region Transport Payment - Grabar adicionales
        public TasTransportPaymentAditional TasTransportPaymentAdtional_Save(TasTransportPaymentAditional obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.TrcID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasTransportPaymentAditional>(obj);

                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasTransportPaymentAditional>(obj);
                    }

                    uow.SaveChangesTransaction();



                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return obj;
        }
        #endregion

        #endregion

        #region Transport Payment Calculate

        #region Transport Payment Calculate - Paginated

        public DataTableAdapter TasTransportPaymentCalculate_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasTransportPaymentCalculate_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Transport Payment Calculate - Update
        public void TasTransportPayment_Up(TasTransportPaymentUp obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.cPaymentID != 0)
                    {
                        if (obj.cFlag == 1)
                        {
                            if (obj.cDateInvoice == null) { obj.cDateInvoice = DateTime.Now; }
                            if (obj.cDatePayment == null) { obj.cDatePayment = DateTime.Now; }

                            if (obj.cNumberInvoice.Length > 0)
                            {
                                obj.SecStatus = 2;  //Facturado
                            }
                            else
                            {
                                obj.SecStatus = 1; //Sin Facturar
                            }
                        }

                        uow.TechnicalAssistanceRepository.TasTransportPayment_Up(obj);
                    }
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Payment Calculate - Obtener detalles
        public List<TasTransportPaymentCalculateDetailCE> TasTransportPaymentCalculate_S(int PymID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasTransportPaymentCalculate_S(PymID);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #endregion

        #region Transport Parameters
        #region Transport Parameters - Paginated

        public DataTableAdapter TasTransportParameters_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasTransportParameters_P(dr);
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

        #region Transport Parameters - Grabar
        public TasTransportParameters TasTransportParameters_Save(TasTransportParameters obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {

                    if (obj.TspID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasTransportParameters>(obj);

                    }
                    else
                    {

                        uow.TechnicalAssistanceRepository.Add<TasTransportParameters>(obj);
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
        #endregion


    }
}
