using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public void TasInputOutputMaterialDetail_Save(List<TasInputOutputMaterialDetail> obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                uow.TechnicalAssistanceRepository.Attach<TasInputOutputMaterialDetail>(obj);
                uow.SaveChangesTransaction();
            }
            //TasInputOutputMaterialDetail tiomd = new TasInputOutputMaterialDetail();

            //using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            //{
            //    try
            //    {
            //        if (obj.IomID != 0)
            //        {
            //            uow.TechnicalAssistanceRepository.Attach<TasInputOutputMaterialDetail>(obj);
            //        }
            //        else
            //        {
            //            uow.TechnicalAssistanceRepository.Add<TasInputOutputMaterialDetail>(obj);
            //        }
            //        uow.SaveChangesTransaction();
            //    }
            //    catch (Exception ex)
            //    {

            //        throw ex.GetBaseException();
            //    }
            //    return tiomd;
            //}
        }


        public DataTableAdapter TasInputOutputMaterialDetail_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasInputOutputMaterialDetail_P(dt);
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
