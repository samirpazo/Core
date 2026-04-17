using System;
using System.Collections.Generic;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.Domain.IRepository;
using SunExpert.Logger;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {

        #region Save
        public TicEquipmentAssignamentDetail TicEquipmentAssignamentDetail_Save(TicEquipmentAssignamentDetail obj)
        {
            using (IInformationTechnologyUow uow = GetUoWInstance())
            {
                try
                {
                    if (obj.AsdID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicEquipmentAssignamentDetail>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicEquipmentAssignamentDetail>(obj);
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

        #region Listar y buscar detalles
        public List<TicEquipmentAssignamentDetailCE> TicEquipmentAssignamentDetail_L(TicEquipmentAssignamentDetailFilter fil)
        {
            using (IInformationTechnologyUow uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentAssignamentDetail_L(fil);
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
