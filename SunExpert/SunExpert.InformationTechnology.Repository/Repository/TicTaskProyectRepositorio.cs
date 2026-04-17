using SunExpert.Helper.Plugin;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {
        public DataTableAdapter TicTaskProyect_P(DataTableRequest dt, int requestID)
        {
            return _DbContext.TicTaskProyect_P(dt, requestID);
        }
    }
}
