using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IEvent
    {

        public string Name { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public DateTime TimeStart { get; set; }
        public DateTime TimeEnd { get; set; }
        public List<IMember> RegisteredMembers { get; } //er det godt at Event sørger for member management?

        public void AddMemberToEvent(IMember member);
        public void RemoveMemberFromEvent(IMember member);
        public bool MemberExist(IMember member);




    }
}
