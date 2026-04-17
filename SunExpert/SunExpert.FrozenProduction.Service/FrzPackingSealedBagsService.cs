using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzPackingSealedBags_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingSealedBags_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }


        public List<FrzPackingSealedBags> FrzPackingSealedBags_Save(List<FrzPackingSealedBags> obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in obj)
                    {

                        if (item.PssID != 0)
                        {
                            uow.FrozenProductionRepository.Attach<FrzPackingSealedBags>(item);
                        }
                        else
                        {
                            uow.FrozenProductionRepository.Add<FrzPackingSealedBags>(item);
                        }
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }

        public List<FrzPackingSealedBagsCE> FrzPackingSealedBags_L(FrzPackingSealedBags obj)
        {
            List<FrzPackingSealedBagsCE> list;

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingSealedBags_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;
        }

        public List<FrzIncomePalletRepackingCE> FrzPackingSealedBags_L_Reempaque()
        {
            List<FrzIncomePalletRepackingCE> list;

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingSealedBags_L_Reempaque();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;
        }

        //public GenDefinitionDetailCE getTypePacking(GenDefinitionDetailCE obj)
        //{           
        //    using (IFrozenProductionUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {
        //            return  uow.FrozenProductionRepository.getTypePacking(obj);
        //        }
        //        catch (Exception ex)
        //        {
        //            LogHelper.Log(LogTarget.File, ex);
        //            throw ex;
        //        }
        //    }          
        //}
    }
}
