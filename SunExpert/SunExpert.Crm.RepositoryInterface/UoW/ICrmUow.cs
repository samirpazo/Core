using System;
using SunExpert.Crm.RepositoryInterface.Repository;
using SunExpert.Framework.DataUoWInterface;

namespace SunExpert.Crm.RepositoryInterface.UoW
{
    public partial interface ICrmUoW : IUoWDev, IDisposable
    {
        ICrmRepository CrmRepository { get; }
    }
}
