using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceRepository
    {
        #region guardar en el log de ingreso al bus
        public void HmnEntryPersonBus_Log(HmnEntryPersonBus obj)
        {
            _DbContext.HmnEntryPersonBus_Log(obj);
        }
        #endregion
    }
}
