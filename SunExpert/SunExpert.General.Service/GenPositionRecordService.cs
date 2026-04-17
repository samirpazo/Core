using System;
using System.Collections.Generic;
using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public void saveFunction(List<GenPositionFunctionRecord> objs)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in objs)
                    {
                        uow.Attach<GenPositionFunctionRecord>(item);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public void saveReport(List<GenPositionReportRecord> objs)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in objs)
                    {
                        uow.Attach<GenPositionReportRecord>(item);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public void saveIndicator(List<GenPositionIndicatorRecord> objs)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in objs)
                    {
                        uow.Attach<GenPositionIndicatorRecord>(item);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public void saveProfile(List<GenPositionProfileRecord> objs)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in objs)
                    {
                        uow.Attach<GenPositionProfileRecord>(item);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
