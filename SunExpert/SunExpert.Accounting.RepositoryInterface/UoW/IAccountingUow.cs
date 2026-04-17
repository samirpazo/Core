using SunExpert.Accounting.RepositoryInterface.Repository;
using SunExpert.Framework.DataUoWInterface;
using System;

namespace SunExpert.Accounting.RepositoryInterface.UoW
{
    public partial  interface IAccountingUoW : IUoWDev, IDisposable
    {
        IAccountingRepository AccountingRepository { get; }
    }
}
