using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IMemberRepository
    {


        public int Count { get; }
        List<IMember> GetAll();
        IMember GetMemberByMobile(string mobile);
        void AddMember(IMember member);
        void RemoveMemberByMobile(string mobile);
        void PrintAllMembers();
        void UpdateMemberDetails(string mobile, string mail, string boatSpace, string city, string name);
        List<IMember> SortByMostBooked();
        IMember GetMemberWithMostBookings();
        string ToString();

        
    }
}
