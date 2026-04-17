using System;
using System.Collections.Generic;

namespace SunExpert.Framework.DataRepositoryInterface
{
    public interface IRepositoryDev : IDisposable
    {
        void Add<T>(T entity) where T : class;
        void Add<T>(IEnumerable<T> entities) where T : class;
        void Attach<T>(T entity) where T : class;
        void Attach<T>(IEnumerable<T> entities) where T : class;
    }
}
