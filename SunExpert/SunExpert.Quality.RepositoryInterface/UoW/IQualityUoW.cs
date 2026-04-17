using SunExpert.Framework.DataUoWInterface;
using System;

namespace SunExpert.Quality.RepositoryInterface
{
    public interface IQualityUoW : IUoWDev, IDisposable
    {
        IQualityRepository QualityRepository { get; }
    }
}
