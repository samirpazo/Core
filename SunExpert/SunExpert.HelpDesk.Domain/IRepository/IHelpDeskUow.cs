using System;
using SunExpert.Framework.DataUoWInterface;

namespace SunExpert.HelpDesk.Domain.IRepository
{
    public interface IHelpDeskUow : IUoWDev, IDisposable
    {
        IHelpDeskRepository HelpDeskRepository { get; }
    }
}
