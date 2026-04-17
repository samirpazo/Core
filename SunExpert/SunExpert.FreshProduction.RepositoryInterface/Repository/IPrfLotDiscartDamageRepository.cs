using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        #region Lot Discart Damage - Listar todos los daños
        List<PrfLotDiscartDamageCE> PrfLotDiscartDamage_L(byte TypeCultive, int RcfID);
        #endregion

        #region Lot Discart Damage - Cabecera
        PrfLotDiscartDamageHeaderCE PrfLotDiscartDamageHeader_S(int RcfID);
        #endregion

        #region  Lot Discart Damage - Pagination
        DataTableAdapter PrfLotDiscardDamage_P(DataTableRequest dtr);
        #endregion

        #region Lot Discart Damage - Tranferir a Congelado
        PrfReceptionFreshCE PrfLotDiscartDamageTranfer_S(PrfReceptionFreshCE obj);
        #endregion

    }
}
