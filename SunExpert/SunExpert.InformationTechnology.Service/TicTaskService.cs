using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {
        #region Paginacion
        public DataTableAdapter TicTask_P(DataTableRequest obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTask_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion

        #region Guardar
        public TicTask TicTask_Save(TicTask obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TskID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicTask>(obj);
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

        #region Guardar Masivo
        public List<TicTask> TicTask_SaveMassive(List<TicTask> tasks)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var task in tasks)
                    {
                        if (task.TskID != 0)
                        {
                            uow.InformationTechnologyRepository.Attach(task);
                        }
                        else
                        {
                            uow.InformationTechnologyRepository.Add<TicTask>(task);
                        }
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return tasks;
            }
        }
        #endregion

        #region Personal de TI
        public List<TicWorkerCE> TicPerson_SearchByArea(TicTaskFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicPerson_SearchByArea(obj);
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
        public List<TicTileProyectCE> TicProyect_SearchByArea(TicTaskFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicProyect_SearchByArea(obj);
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
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.area_SearchByAreaName(obj);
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
        public List<TicStatusTrelloCE> TicStatusTrello_List(TicProjectCE obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicStatusTrello_List(obj);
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
        public TicTaskCE TicTask_TicketByMonth(TicTaskFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTask_TicketByMonth(obj);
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
        public List<TicTaskCE> TicTask_ByResponsible(TicTaskFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTask_ByResponsible(obj);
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
        public List<TicTaskCE> TicTask_ByArea(TicTaskFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTask_ByArea(obj);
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
        public List<TicTaskCE> TicTaskSummary(TicTaskFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTaskSummary(obj);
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
        public List<TicTaskCE> TicTask_LastMonth(TicTaskFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTask_LastMonth(obj);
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
        public List<TictaskProyectTarget> TicTaskTarget_byProyect(TictaskProyectTarget obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTaskTarget_byProyect(obj);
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
        public List<TicTaskCondition> TicCondition_byTask(TicTaskCondition obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicCondition_byTask(obj);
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
        public TicTaskCondition TicCondition_Save(TicTaskCondition obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TkcID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicTaskCondition>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicTaskCondition>(obj);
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
        public List<TicTaskConditionCE> TicTaskCondition_Task(TicTaskConditionCE obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTaskCondition_Task(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<TicTaskCE> TicTask_byTskStatus(TicTaskCE obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTask_byTskStatus(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #region tickets general summary
        public List<TicTaskUnloadExcelCE> TicTaskGeneralSummary(TicTaskFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTaskGeneralSummary(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion 

        public List<TicTaskCE> TicTaskHistory_L(TicTaskCE obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTaskHistory_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public TicTaskCE TicTask_Transfer(TicTaskCE obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTask_Transfer(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<TicTaskCE> TicTask_SubTasksByParent(TicTaskCE obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTask_SubTasksByParent(obj);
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
