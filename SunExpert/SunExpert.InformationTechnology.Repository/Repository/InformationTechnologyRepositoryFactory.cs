using SunExpert.Framework.DataContextInterface;
using SunExpert.InformationTechnology.RepositoryInterface.Repository;

namespace SunExpert.InformationTechnology.Repository
{
    public static class InformationTechnologyRepositoryFactory
    {
        public static IInformationTechnologyRepository InformationTechnologyRepository(IContextDbContext db)
        {
            return new InformationTechnologyRepository(db);
        }
    }
}
