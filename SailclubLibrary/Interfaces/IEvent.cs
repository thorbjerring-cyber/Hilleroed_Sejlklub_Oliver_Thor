using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IEvent
    {

        string Name { get; set; }
        string Description { get; set; }
        string Location { get; set; }
        DateTime TimeStart { get; set; }
        DateTime TimeEnd { get; set; }
        List<IMember> RegisteredMembers { get; } //er det godt at Event sørger for member management?

        void AddMemberToEvent(IMember member);
        void RemoveMemberFromEvent(IMember member);
        bool MemberExist(IMember member);

        bool IsUpcoming { get; }
        bool IsActive { get; }
        bool IsOld { get; }

        string ToString();

    }
}
