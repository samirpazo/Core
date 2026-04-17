
using System;
using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        #region Paginado
        public DataTableAdapter GenCampaignArea_P(DataTableRequest dt)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenCampaignArea_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Guardar campaña por área
        public GenCampaignArea GenCampaignArea_Save(GenCampaignArea obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CmaID != 0)
                    {
                        uow.GeneralRepository.Attach<GenCampaignArea>(obj);
                    }
                    else
                    {
                        uow.GeneralRepository.Add<GenCampaignArea>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return obj;
            }
        }
        #endregion
    }
}
