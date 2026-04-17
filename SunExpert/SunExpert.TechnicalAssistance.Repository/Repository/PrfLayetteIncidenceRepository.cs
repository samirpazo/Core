using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {

        public DataTableAdapter PrfLayetteIncidence_P(DataTableRequest obj)
        {
            return _DbContext.PrfLayetteIncidenceByPagination(obj);
        }
        /* public List<TasSector> Sector_List(string Search)
         {
             return _DbContext.Sector_List(Search);
         }*/

    }
}