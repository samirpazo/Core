using System;
using SunExpert.Framework.DataUoWInterface;


namespace SunExpert.Security.RepositoryInterface
{
    public interface ISecurityUoW : IUoWDev, IDisposable
    {
        ISecurityRepository SecurityRepository { get; }
    }

}