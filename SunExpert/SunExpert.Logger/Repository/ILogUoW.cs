using System;
using SunExpert.Framework.DataUoWInterface;

namespace SunExpert.Logger
{
    public interface ILogUoW : IUoWDev, IDisposable
    {
        ILogRepository LogRepository { get; }
    }
}
