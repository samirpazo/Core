using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        #region Lot Discart Damage - Pagination
        DataTableAdapter PrfLotDiscardDamage_P(DataTableRequest dtr);
        #endregion

        #region #region Lot Discart Damage - Guardar Daños de Lote despues de Calibrado
        PrfLotDiscartDamageHeader PrfLotDiscartDamage_S(PrfLotDiscartDamageHeader obj);

        #endregion

        #region Lot Discart Damage - Listar todos los daños

        List<PrfLotDiscartDamageCE> PrfLotDiscartDamage_L(byte TypeCultive, int RcfID);
        #endregion

        #region Lot Discart Damage - Cabecera
        PrfLotDiscartDamageHeaderCE PrfLotDiscartDamageHeader_S(int RcfID);
        #endregion

        #region Lot Discart Damage - Tranferir a Congelado
        PrfReceptionFreshCE PrfLotDiscartDamageTranfer_S(PrfReceptionFreshCE obj);
        #endregion

    }
}
