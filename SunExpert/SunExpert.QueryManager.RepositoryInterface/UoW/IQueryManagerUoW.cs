using System;
using SunExpert.Framework.DataUoWInterface;
using SunExpert.QueryManager.RepositoryInterface.Repository;

namespace SunExpert.QueryManager.RepositoryInterface.UoW
{
    public interface IQueryManagerUoW : IUoWDev, IDisposable
    {
        IQueryManagerRepository QueryManagerRepository { get; }
    }
}
