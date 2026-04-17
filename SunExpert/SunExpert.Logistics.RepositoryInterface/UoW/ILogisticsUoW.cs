using System;
using SunExpert.Framework.DataUoWInterface;
using SunExpert.Logistics.RepositoryInterface.Repository;

namespace SunExpert.Logistics.RepositoryInterface.UoW
{

    public interface ILogisticsUoW : IUoWDev, IDisposable
    {
        ILogisticsRepository LogisticsRepository { get; }
    }
}
