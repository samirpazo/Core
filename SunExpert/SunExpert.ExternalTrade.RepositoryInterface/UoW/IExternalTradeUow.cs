using System;
using SunExpert.ExternalTrade.RepositoryInterface.Repository;
using SunExpert.Framework.DataUoWInterface;

namespace SunExpert.ExternalTrade.RepositoryInterface.UoW
{
    public interface IExternalTradeUoW : IUoWDev, IDisposable
    {
        IExternalTradeRepository ExternalTradeRepository { get; }
    }
}
