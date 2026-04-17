using Framework.Domain.bus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Domain
{
    public class AgregateRoot
    {

        private List<DomainEvent> domainEvents = new List<DomainEvent>();

         public List<DomainEvent> pullDomainEvents()
        {
            List<DomainEvent> events = domainEvents;

            domainEvents = new List<DomainEvent>() ;

            return events;
        }

        protected void record(DomainEvent evt) {
            domainEvents.Add(evt);
        }
    }
}
