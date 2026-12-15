using SailclubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
using SailclubLibrary.Exceptions;

namespace SailclubLibrary.Services
{
    public class EventRepository : IEventRepository
    {
        #region Instance Fields
        List<IEvent> _eventList;
        #endregion
        #region Constructor
        public EventRepository()
        {
            _eventList = new List<IEvent>();
        }
        #endregion
        #region Methods
        public void AddEvent(IEvent eventToBeAdded)
        {
            if (EventExist(eventToBeAdded) != true)
            {
                _eventList.Add(eventToBeAdded);
            }
            throw new EventDescriptionExist("Event with the same description already exist");
        }

        public bool EventExist(IEvent eventToBeChecked)
        {
            foreach (IEvent item in _eventList)
            {
                if (item.Description == eventToBeChecked.Description)
                {
                    return true;
                }

            }
            return false;
        }

        public List<IEvent> GetActiveEvents()
        {
            List<IEvent> ToBeReturned = new List<IEvent>();
            foreach (IEvent item in _eventList)
            {
                if (item.IsActive)
                {
                    ToBeReturned.Add(item);
                }
            }
            return ToBeReturned;
        }

        public List<IEvent> GetAllEvents()
        {
            return new List<IEvent>(_eventList);
        }

        public List<IEvent> GetOldEvents()
        {
            List<IEvent> ToBeReturned = new List<IEvent>();
            foreach (IEvent item in _eventList)
            {
                if (item.IsOld)
                {
                    ToBeReturned.Add(item);
                }
            }
            return ToBeReturned;
        }

        public List<IEvent> GetUpcomingEvents()
        {
            List<IEvent> ToBeReturned = new List<IEvent>();
            foreach (IEvent item in _eventList)
            {
                if (item.IsUpcoming)
                {
                    ToBeReturned.Add(item);
                }
            }
            return ToBeReturned;
        }

        public void PrintAllEvents()
        {
            foreach (IEvent item in _eventList)
            {
                Console.WriteLine(item);
            }
        }

        public void RemoveEvent(IEvent eventToBeRemoved)
        {
            _eventList.Remove(eventToBeRemoved);
        }

        public void UpdateEvent(IEvent oldEvent, IEvent newEvent)
        {
            _eventList[_eventList.IndexOf(oldEvent)] = newEvent;
        }
        #endregion
    }
}
