using System;
using SunExpert.Framework.DataUoWInterface;
using SunExpert.HumanResource.RepositoryInterface.Repository;

namespace SunExpert.HumanResource.RepositoryInterface
{
    public partial  interface IHumanResourceUoW : IUoWDev, IDisposable
    {
        IHumanResourceRepository HumanResourceRepository { get; }
    }
}
