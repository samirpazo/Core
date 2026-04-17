using System;
using SunExpert.Framework.DataUoWInterface;
using SunExpert.Management.RepositoryInterface;

namespace SunExpert.Management.Repository
{
    public interface IManagementUoW : IUoWDev, IDisposable
    {
        IManagementRepository ManagementRepository { get; }
    }

}

