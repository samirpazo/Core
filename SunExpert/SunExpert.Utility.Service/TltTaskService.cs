using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.Domain.Filter;
using SunExpert.Utility.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.Utility.Service
{
    public partial class UtilityService
    {
        #region Paginacion
        public DataTableAdapter TltTask_P(DataTableRequest obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTask_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion

        #region Guardar
        public TltTask TltTask_Save(TltTask obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TskID != 0)
                    {
                        uow.UtilityRepository.Attach(obj);
                    }
                    else
                    {
                        uow.UtilityRepository.Add<TltTask>(obj);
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

        #region Personal de TI
        public List<TltWorkerCE> TltPerson_SearchByArea(TltTaskFilter obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltPerson_SearchByArea(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion

        #region Listado de proyectos
        public List<TltTileProyectCE> TltProyect_SearchByArea(TltTaskFilter obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltProyect_SearchByArea(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion

        #region search areaname
        public List<GenAreaCE> area_SearchByAreaName(GenAreaFilter obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.area_SearchByAreaName(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion

        #region Listar tarea por estado
        public List<TltStatusTrelloCE> TltStatusTrello_List(TltProjectCE obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltStatusTrello_List(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion

        #region tickets por mes
        public TltTaskCE TltTask_TicketByMonth(TltTaskFilter obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTask_TicketByMonth(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region tickets por responsable
        public List<TltTaskCE> TltTask_ByResponsible(TltTaskFilter obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTask_ByResponsible(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region tickets por area
        public List<TltTaskCE> TltTask_ByArea(TltTaskFilter obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTask_ByArea(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion  

        #region tickets summary
        public List<TltTaskCE> TltTaskSummary(TltTaskFilter obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTaskSummary(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion 

        #region tickets de los ultimos 6 meses
        public List<TltTaskCE> TltTask_LastMonth(TltTaskFilter obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTask_LastMonth(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region tickets por area
        public List<TltTaskProyectTarget> TltTaskTarget_byProyect(TltTaskProyectTarget obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTaskTarget_byProyect(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        #region list codiiton by task
        public List<TltTaskCondition> TltCondition_byTask(TltTaskCondition obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltCondition_byTask(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion 
        #region Guardar
        public TltTaskCondition TltCondition_Save(TltTaskCondition obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TkcID != 0)
                    {
                        uow.UtilityRepository.Attach<TltTaskCondition>(obj);
                    }
                    else
                    {
                        uow.UtilityRepository.Add<TltTaskCondition>(obj);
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
        public List<TltTaskConditionCE> TltTaskCondition_Task(TltTaskConditionCE obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTaskCondition_Task(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<TltTaskCE> TltTask_byTskStatus(TltTaskCE obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTask_byTskStatus(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #region tickets general summary
        public List<TltTaskUnloadExcelCE> TltTaskGeneralSummary(TltTaskFilter obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTaskGeneralSummary(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion 

        public List<TltTaskCE> TltTaskHistory_L(TltTaskCE obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTaskHistory_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public TltTaskCE TltTask_Transfer(TltTaskCE obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTask_Transfer(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
    }
}
