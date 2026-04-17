using System;
using System.Collections.Generic;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {
        #region Listar todos los proyectos
        public List<TicProjectCE> TicProject_List()
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicProject_List();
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
