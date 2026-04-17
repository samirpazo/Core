using System;
using SunExpert.Framework.DataUoWInterface;
using SunExpert.Utility.RepositoryInterface.Repository;

namespace SunExpert.Utility.RepositoryInterface.UoW
{
    public interface IUtilityUoW : IUoWDev, IDisposable
    {
        IUtilityRepository UtilityRepository { get; }
    }
}
