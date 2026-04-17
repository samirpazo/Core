using System;
using SunExpert.Framework.DataUoWInterface;
using SunExpert.FrozenProduction.RepositoryInterface.Repository;

namespace SunExpert.FrozenProduction.RepositoryInterface.UoW
{
    public interface IFrozenProductionUoW : IUoWDev, IDisposable
    {
        IFrozenProductionRepository FrozenProductionRepository { get; }
    }
}
