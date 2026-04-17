using System;
using SunExpert.Framework.DataUoWInterface;
using SunExpert.InformationTechnology.RepositoryInterface.Repository;

namespace SunExpert.InformationTechnology.RepositoryInterface.UoW
{
    public interface IInformationTechnologyUoW : IUoWDev, IDisposable
    {
        IInformationTechnologyRepository InformationTechnologyRepository { get; }
    }
}
