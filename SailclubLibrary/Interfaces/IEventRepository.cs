using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IEventRepository
    {
        #region Methods
        bool EventExist(IEvent eventToBeChecked);
        void AddEvent(IEvent eventToBeAdded);
        void RemoveEvent(IEvent eventToBeRemoved);
        void UpdateEvent(IEvent oldEvent, IEvent newEvent);

        List<IEvent> GetAllEvents();
        List<IEvent> GetUpcomingEvents();
        List<IEvent> GetOldEvents();
        List<IEvent> GetActiveEvents();

        void PrintAllEvents();
        #endregion

    }
}
