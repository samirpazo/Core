using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.RepositoryInterface.Repository;
using System;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository : RepositoryDev, ISaleRepository
    {
        #region Variales
        protected SaleContext _DbContext;
        #endregion
        #region Constructor
        public SaleRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (SaleContext)context;
        }
        public DataTableAdapter PrfSampleQuantity_P(DataTableRequest dt)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
