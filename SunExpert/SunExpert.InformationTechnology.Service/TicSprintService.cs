using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {
        #region Sprint
        public DataTableAdapter TicSprint_P(DataTableRequest obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                return uow.InformationTechnologyRepository.TicSprint_P(obj);
            }
        }

        public TicSprint TicSprint_Save(TicSprint obj)
        {
            try
            {
                using (IInformationTechnologyUoW uow = GetUoWInstance())
                {
                    if (obj.TspID > 0)
                        uow.InformationTechnologyRepository.Attach(obj);
                    else
                        uow.InformationTechnologyRepository.Add(obj);

                    uow.SaveChangesTransaction();
                    return obj;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw;
            }
        }

        public List<TicSprintCE> TicSprint_L(TicSprintFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                return uow.InformationTechnologyRepository.TicSprint_L(obj);
            }
        }

        public TicSprintCE TicSprint_Activate(int TspID, int UsrID)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                return uow.InformationTechnologyRepository.TicSprint_Activate(TspID, UsrID);
            }
        }

        public TicSprintCE TicSprint_Complete(int TspID, int UsrID)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                return uow.InformationTechnologyRepository.TicSprint_Complete(TspID, UsrID);
            }
        }
        public TicTaskBacklogCE TicTask_AssignTask(int TskID, int TspID, int UsrID)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                return uow.InformationTechnologyRepository.TicTask_AssignTask(TskID, TspID, UsrID);
            }
        }

        public TicTaskBacklogCE TicTask_RemoveTask(TicSprintTask obj, int UsrID)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                return uow.InformationTechnologyRepository.TicTask_RemoveTask(obj, UsrID);
            }
        }

        public List<TicTaskBacklogCE> TicTask_GetTasksBySprint(TicSprintFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                return uow.InformationTechnologyRepository.TicTask_GetTasksBySprint(obj);
            }
        }

        public List<TicSprintcolumns> TicSprint_GetBoardColumns()
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                return uow.InformationTechnologyRepository.TicSprint_GetBoardColumns();
            }
        }
        #endregion
    }
}
