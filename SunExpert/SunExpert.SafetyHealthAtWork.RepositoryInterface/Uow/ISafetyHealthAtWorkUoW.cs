using System;
using SunExpert.Framework.DataUoWInterface;
using SunExpert.SafetyHealthAtWork.RepositoryInterface;

namespace SunExpert.SafetyHealthAtWork.RepositoryInterface.Uow
{
    public interface ISafetyHealthAtWorkUoW : IUoWDev, IDisposable
    {
        ISafetyHealthAtWorkRepository SafetyHealthAtWorkRepository { get; }
    }
}
