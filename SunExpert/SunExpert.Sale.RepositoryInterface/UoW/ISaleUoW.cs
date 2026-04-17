using System;
using SunExpert.Framework.DataUoWInterface;
using SunExpert.Sale.RepositoryInterface.Repository;

namespace SunExpert.Sale.RepositoryInterface.UoW
{
    public interface ISaleUoW : IUoWDev, IDisposable
    {
        ISaleRepository SaleRepository { get; }
    }
}
