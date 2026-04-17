using System;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasMarginPrice_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = null;// uow.TechnicalAssistanceRepository.TasMarginPrice_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public TasMarginPrice TasMarginPrice_Save(TasMarginPrice obj)
        {
            TasMarginPrice agf = new TasMarginPrice();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.MprID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasMarginPrice>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasMarginPrice>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }


    }
}

