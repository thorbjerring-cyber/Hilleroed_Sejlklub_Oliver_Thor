using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IEvent
    {
        #region Properties
        string Name { get; set; }
        string Description { get; set; }
        string Location { get; set; }
        DateTime TimeStart { get; set; }
        DateTime TimeEnd { get; set; }
        bool IsUpcoming { get; }
        bool IsActive { get; }
        bool IsOld { get; }        
        List<IMember> RegisteredMembers { get; } //er det godt at Event sørger for member management?
        #endregion
        #region Methods
        void AddMemberToEvent(IMember member);
        void RemoveMemberFromEvent(IMember member);
        bool MemberExist(IMember member);
        string ToString();
        #endregion
    }
}
