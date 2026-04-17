using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        #region Lot Discart Damage - Listar todos los daños
        public List<PrfLotDiscartDamageCE> PrfLotDiscartDamage_L(byte TypeCultive, int RcfID)
        {
            return _DbContext.PrfLotDiscartDamage_L(TypeCultive, RcfID);
        }
        #endregion

        #region Lot Discart Damage - Cabecera
        public PrfLotDiscartDamageHeaderCE PrfLotDiscartDamageHeader_S(int RcfID)
        {
            return _DbContext.PrfLotDiscartDamageHeader_S(RcfID);
        }
        #endregion

        #region  #region  Lot Discart Damage - Pagination
        public DataTableAdapter PrfLotDiscardDamage_P(DataTableRequest dtr)
        {
            return _DbContext.PrfLotDiscardDamage_P(dtr);
        }
        #endregion

        #region Lot Discart Damage - Tranferir a Congelado
        public PrfReceptionFreshCE PrfLotDiscartDamageTranfer_S(PrfReceptionFreshCE obj)
        {
            return _DbContext.PrfLotDiscartDamageTranfer_S(obj);
        }
        #endregion

    }
}
