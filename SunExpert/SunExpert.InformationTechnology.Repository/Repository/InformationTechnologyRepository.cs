using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.InformationTechnology.RepositoryInterface.Repository;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository : RepositoryDev, IInformationTechnologyRepository
    {
        #region Variables
        protected InformationTechnologyContext _DbContext;
        #endregion

        #region Constructor
        public InformationTechnologyRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (InformationTechnologyContext)context;
        }

        #endregion
    }
}
