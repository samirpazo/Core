using System;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasVariety_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVariety_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public TasVariety TasVariety_Save(TasVariety obj)
        {
            TasVariety agf = new TasVariety();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.VrtID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasVariety>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasVariety>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }
        //public TasVariety TasVariety_Update(TasVariety obj)
        //{
        //    TasVariety agf = new TasVariety();
        //    using (ITechnicalAssistanceUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {
        //            //uow.BeginTransaction();
        //            // if (obj.VrtID != 0)
        //            //  uow.TechnicalAssistanceRepository.Attach<TasVariety>(obj);
        //            // else uow.TechnicalAssistanceRepository.Add<TasVariety>(obj);
        //            uow.Attach<TasVariety>(obj);
        //            uow.SaveChangesTransaction();
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex.GetBaseException();
        //        }
        //        return agf;
        //    }
        //}

    }
}
