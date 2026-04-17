using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {

        #region Paginacion
        public DataTableAdapter TicEquipmentAssignamentNew_P(DataTableRequest dt)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentAssignamentNew_P(dt);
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
        public TicEquipmentAssignamentNew TicEquipmentAssignamentNew_Save(TicEquipmentAssignamentNew obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.EanID != 0)
                    {
                        List<TicEquipmentAssignamentNewDetail> details = obj.ItemsDetail;
                        obj.ItemsDetail = null;
                        uow.InformationTechnologyRepository.Attach(obj);

                        if (details != null)
                        {

                            for (int i = 0; i < details.Count; i++)
                            {

                                if (details[i].EadID != 0)
                                {
                                    uow.InformationTechnologyRepository.Attach(details[i]);
                                }
                                else
                                {
                                    details[i].EanID = obj.EanID;
                                    uow.InformationTechnologyRepository.Add(details[i]);
                                }
                            }
                        }
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicEquipmentAssignamentNew>(obj);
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
        public TicEquipmentAssignamentNewCE TicEquipmentAssignamentNew_L(int EanID, int Devolution)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentAssignamentNew_L(EanID, Devolution);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<TicEquipmentDetailDevolutionCE> TicEquipmentAssignamentNew_LD(int EanID)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentAssignamentNew_LD(EanID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public TicDevolution TicDevolution_SaveDevolution(TicDevolution obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TdtID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicDevolution>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicDevolution>(obj);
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


        public DataTable TicEquipmentAssignamentNew_Excel(DataTableRequest obj)
        {

            DataTable list = new DataTable();
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.InformationTechnologyRepository.TicEquipmentAssignamentNew_Excel(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }


        public List<TicEquipmentAssignamentNewCE> TicAssignamentWithUsersExpired_L(TicEquipmentAssignamentNewFilter flt)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicAssignamentWithUsersExpired_L(flt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
    }
}
