using System;
using Hangfire;
using Unity;

namespace SunExpert.Api.Sunshine.App_Start.Hangfire
{
    /// <summary>
    /// Activador de Jobs para Hangfire usando Unity DI.
    /// </summary>
    public class UnityJobActivator : JobActivator
    {
        private readonly IUnityContainer _container;

        public UnityJobActivator(IUnityContainer container)
        {
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        public override object ActivateJob(Type jobType)
        {
            return _container.Resolve(jobType);
        }

        public override JobActivatorScope BeginScope(JobActivatorContext context)
        {
            return new UnityJobActivatorScope(_container.CreateChildContainer());
        }

        private class UnityJobActivatorScope : JobActivatorScope
        {
            private readonly IUnityContainer _container;

            public UnityJobActivatorScope(IUnityContainer container)
            {
                _container = container;
            }

            public override object Resolve(Type type)
            {
                return _container.Resolve(type);
            }

            public override void DisposeScope()
            {
                _container.Dispose();
            }
        }
    }
}
