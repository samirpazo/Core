using System;
using SunExpert.Framework.DataUoWInterface;


namespace SunExpert.General.RepositoryInterface
{
    public interface IGeneralUoW : IUoWDev, IDisposable
    {
        IGeneralRepository GeneralRepository { get; }
    }

}