using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.HelpDesk.Domain.IRepository;

namespace SunExpert.HelpDesk.Repository
{
    public partial class HelpDeskRepository : RepositoryDev, IHelpDeskRepository
    {

        #region Variables
        protected HelpDeskContext _DbContext;
        #endregion

        #region Constructor
        public HelpDeskRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (HelpDeskContext)context;
        }
        #endregion


    }
}
