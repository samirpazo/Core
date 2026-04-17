using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {

        #region Paginacion
        public DataTableAdapter TicBrandComponent_P(DataTableRequest dt)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicBrandComponent_P(dt);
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
        public TicBrandComponent TicBrandComponent_Save(TicBrandComponent obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TbcID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicBrandComponent>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicBrandComponent>(obj);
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


        #region Listar y buscar
        public List<TicBrandComponentCE> TicBrandComponent_L(TicBrandComponentFilter fil)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicBrandComponent_L(fil);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

    }
}
