using System.Collections.Generic;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Domain;

namespace SunExpert.Helper.Repository
{
    public class HelperRepository : RepositoryDev
    {
        #region Variables
        protected HelperContext _DbContext;
        #endregion


        #region Constructor
        public HelperRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (HelperContext)context;
        }
        #endregion

        public List<GenParameterSystemVarcharCE> GenParametersSystemVarchar()
        {
            return _DbContext.GenParametersSystemVarchar();
        }
        public List<GenParameterSystemIntCE> GenParametersSystemInt()
        {
            return _DbContext.GenParametersSystemInt();
        }
        public List<GenParameterSystemTinyintCE> GenParametersSystemTinyint()
        {
            return _DbContext.GenParametersSystemTinyint();
        }
        public List<GenParameterSystemDecimalCE> GenParametersSystemDecimal()
        {
            return _DbContext.GenParametersSystemDecimal();
        }
        public List<GenParameterSystemDateTimeCE> GenParametersSystemDateTime()
        {
            return _DbContext.GenParametersSystemDateTime();
        }
    }
}
