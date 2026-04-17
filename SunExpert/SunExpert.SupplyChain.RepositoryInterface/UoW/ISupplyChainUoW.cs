using SunExpert.Framework.DataUoWInterface;
using SunExpert.SupplyChain.RepositoryInterface.Repository;
using System;

namespace SunExpert.SupplyChain.RepositoryInterface.UoW
{
    public interface ISupplyChainUoW : IUoWDev, IDisposable
    {
        ISupplyChainRepository SupplyChainRepository { get; }
    }
}
