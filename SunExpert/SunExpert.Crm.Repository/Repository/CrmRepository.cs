using System;
using SunExpert.Crm.RepositoryInterface.Repository;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Plugin;

namespace SunExpert.Crm.Repository
{
    public partial class CrmRepository : RepositoryDev, ICrmRepository
    {
        #region Variables
        protected CrmContext _DbContext;
        #endregion

        #region Constructor
        public CrmRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (CrmContext)context;
        }


        public DataTableAdapter PrfSampleQuantity_P(DataTableRequest dt)
        {
            throw new NotImplementedException();
        }


        #endregion
    }
}
