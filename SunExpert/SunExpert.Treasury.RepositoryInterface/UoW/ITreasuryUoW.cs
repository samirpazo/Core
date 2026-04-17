using Sunexpert.Treasury.RepositoryInterface.Repository;
using SunExpert.Framework.DataUoWInterface;
using System;

namespace Sunexpert.Treasury.RepositoryInterface.UoW
{
    public interface ITreasuryUoW : IUoWDev, IDisposable
    {
        ITreasuryRepository TreasuryRepository { get; }
    }
}