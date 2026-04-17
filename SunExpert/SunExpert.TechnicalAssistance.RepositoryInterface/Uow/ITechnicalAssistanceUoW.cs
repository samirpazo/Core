using System;
using SunExpert.Framework.DataUoWInterface;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public interface ITechnicalAssistanceUoW : IUoWDev, IDisposable
    {
        ITechnicalAssistanceRepository TechnicalAssistanceRepository { get; }
    }
}
