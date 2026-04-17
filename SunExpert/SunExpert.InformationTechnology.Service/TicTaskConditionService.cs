using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {
        public DataTableAdapter TicTaskCondition_P(DataTableRequest obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTaskCondition_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public TicTaskCondition TicTaskCondition_Save(TicTaskCondition obj)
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

        public List<TicTaskConditionCE> TicTaskCondition_L(TicTaskConditionCE obj)
        {

            List<TicTaskConditionCE> list = new List<TicTaskConditionCE>();
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.InformationTechnologyRepository.TicTaskCondition_L(obj);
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
