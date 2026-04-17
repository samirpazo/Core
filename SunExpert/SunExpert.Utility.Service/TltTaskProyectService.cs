using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Service
{
    public partial class UtilityService
    {
        #region Paginacion
        public DataTableAdapter TltTaskProyect_P(DataTableRequest obj, int requestID)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTaskProyect_P(obj, requestID);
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
        public TltTaskProyect TltTaskProyect_Save(TltTaskProyect obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TkpID != 0)
                    {
                        uow.UtilityRepository.Attach<TltTaskProyect>(obj);
                    }
                    else
                    {
                        uow.UtilityRepository.Add<TltTaskProyect>(obj);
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
