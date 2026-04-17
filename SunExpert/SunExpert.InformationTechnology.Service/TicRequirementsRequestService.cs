using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {
        public TicRequirementsRequest TicRequirementsRequest_Save(TicRequirementsRequest obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RrID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicRequirementsRequest>(obj);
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

        #region Paginacion
        public DataTableAdapter TicRequirementsRequest_P(DataTableRequest obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicRequirementsRequest_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion


        public List<TicTaskProjectCE> TicTaskProjec(string search)
        {
            List<TicTaskProjectCE> list = new List<TicTaskProjectCE>();

            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.InformationTechnologyRepository.TicTaskProjec(search);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

    }
}
