using SailclubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace SailclubLibrary.Models
{
    public class Event : IEvent //hører en event til i models? går vi ud fra
    {
        #region Instance Fields
        List<IMember> _registeredMembers;
        #endregion
        #region Constructor
        public Event(string name, string description, string location, int startMonth, int startDay, int startHour, int timeSpanInHours, int timeSpanInMinutes)
        {
            Name = name;
            Location = location;
            Description = description;

            TimeStart = new DateTime(DateTime.Now.Year, startMonth,startDay, startHour, 0, 0);  //der kan også være noget omkring årstallet
            //giver fejl hvis tider der ikke er i dato format er givet. f.eks. 25 timer

            TimeEnd = TimeStart.AddHours(timeSpanInHours);
            TimeEnd = TimeEnd.AddMinutes(timeSpanInMinutes);
            //en lidt smartere måde at gøre det på end i booking
            //DateTime klassen er en struct 
            //A struct is a value type that holds its data directly in the instance,
            //rather than through a reference to an object on the heap. When you assign ...
            //derfor kan man side TimeEnd = TimeStart

            _registeredMembers = new List<IMember>();
        }
        #endregion
        #region Properties
        public string Name { get; set ; }
        public string Description { get; set; }
        public string Location { get; set ; }
        public DateTime TimeStart { get ; set ; }
        public DateTime TimeEnd { get ; set; }

        public List<IMember> RegisteredMembers
        {
            get { return _registeredMembers; }
        }

        public bool IsUpcoming
        {
            get
            {
                if (DateTime.Compare(DateTime.Now, TimeStart) < 0)
                {
                    return true;
                }

                return false;
            }
        }

        public bool IsActive
        {
            get
            {
                if (DateTime.Compare(DateTime.Now, TimeStart) > 0 && DateTime.Compare(DateTime.Now,TimeEnd) < 0)
                {
                    return true;
                }
                return false;
            }
        }

        public bool IsOld
        {
            get
            {
                if (DateTime.Compare(DateTime.Now, TimeEnd) > 0 )

                {
                    return true;
                }
                return false;
            }
        }
        #endregion
        #region Methods
        public void AddMemberToEvent(IMember member)
        {
            if (MemberExist(member) == false)
            {
                _registeredMembers.Add(member);
            }
        }
        public void RemoveMemberFromEvent(IMember member)
        {
            _registeredMembers.Remove(member);
        }
        public bool MemberExist(IMember member)
        {
            foreach (IMember existingMember in _registeredMembers)
            {
                if (existingMember.Mobile == member.Mobile)
                {
                    return true;
                }
            }
            return false;
        }

        private string MemberNames()
        {
            string membersString = "";
            foreach (IMember member in _registeredMembers)
            {
                membersString = membersString + member.Name +", ";
            }
            return membersString;
        }

        public override string ToString()
        {
            return $"Name : {Name}, Description : {Description}, Location : {Location}, Date start : {TimeStart}, Date end : {TimeEnd} Members : {MemberNames()} IsUpcoming : {IsUpcoming}, IsActive : {IsActive}, IsOld : {IsOld}, ";
        }
        #endregion

    }
}
