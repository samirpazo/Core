using SunExpert.HelpDesk.Domain.IRepository;
using SunExpert.HelpDesk.Repository;
using SunExpert.HelpDesk.ServiceInterface;

namespace SunExpert.HelpDesk.Service
{
    public partial class HelpDeskService : IHelpDeskService
    {
        private IHelpDeskUow GetUowInstance()
        {
            return new HelpDeskUow();
        }
    }
}
