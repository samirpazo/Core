using System;
using SunExpert.DinningHall.RepositoryInterface.Repository;
using SunExpert.Framework.DataUoWInterface;

namespace SunExpert.DinningHall.RepositoryInterface.UoW
{
    public interface IDinningHallUoW : IUoWDev, IDisposable
    {
        IDinningHallRepository DinningHallRepository { get; }
    }

}
