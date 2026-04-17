using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {
        public DataTableAdapter ExtShipment_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ExternalTradeRepository.ExtShipment_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }


        public ExtShipment ExtShipment_Save(ExtShipment obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.EspID != 0)
                    {

                        List<ExtShipmentNotifier> details = obj.dataNotifiers;
                        obj.dataNotifiers = null;
                        uow.ExternalTradeRepository.Attach(obj);

                        if (details != null)
                        {
                            for (int i = 0; i < details.Count; i++)
                            {
                                details[i].EspID = obj.EspID;
                                uow.ExternalTradeRepository.Attach(details[i]);
                            }
                        }

                        uow.ExternalTradeRepository.Attach<ExtShipment>(obj);
                    }
                    else
                    {
                        uow.ExternalTradeRepository.Add<ExtShipment>(obj);
                    }

                    uow.SaveChangesTransaction();

                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<ExtShipmentCE> ExtShipment_Search(string DocNum)
        {
            List<ExtShipmentCE> list = new List<ExtShipmentCE>();

            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ExternalTradeRepository.ExtShipment_Search(DocNum);
                    return list;
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
            }
        }

        public List<ExtShipmentNotifierCE> ExtShipmentNotifier_S(string EspID)
        {
            List<ExtShipmentNotifierCE> list = new List<ExtShipmentNotifierCE>();

            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ExternalTradeRepository.ExtShipmentNotifier_S(EspID);
                    return list;
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
            }
        }

        public DataTable ExtShipment_InstructionDownload(ExtShipmentCE obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtShipment_InstructionDownload(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }

        #region downloadLetterTemperature
        public DataTable ExtShipment_LetterTemperature(ExtShipmentCE obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtShipment_LetterTemperature(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion

    }
}
