using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {
        public DataTableAdapter TicTaskUsers_P(DataTableRequest obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTaskUsers_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public TicTaskUsers TicTaskUsers_S(TicTaskUsers obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TtuID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicTaskUsers>(obj);
                    }
                    else
                    {

                        uow.InformationTechnologyRepository.Add<TicTaskUsers>(obj);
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
    }
}
