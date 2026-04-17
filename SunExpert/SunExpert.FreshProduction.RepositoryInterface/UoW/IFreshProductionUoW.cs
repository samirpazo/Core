using System;
using Sunexpert.FreshProduction.RepositoryInterface.Repository;
using SunExpert.Framework.DataUoWInterface;

namespace Sunexpert.FreshProduction.RepositoryInterface.UoW
{
    public interface IFreshProductionUoW : IUoWDev, IDisposable
    {
        IFreshProductionRepository FreshProductionRepository { get; }
    }
}