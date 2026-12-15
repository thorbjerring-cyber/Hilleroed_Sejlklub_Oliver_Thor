using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IMemberRepository
    {

        #region Properties
        public int Count { get; }

        #endregion

        #region Methods
        List<IMember> GetAll();
        IMember GetMemberByMobile(string mobile);
        void AddMember(IMember member);
        void RemoveMemberByMobile(string mobile);
        void PrintAllMembers();
        void UpdateMemberDetails(string mobile, string mail, string boatSpace, string city, string name);
        List<IMember> GetMembersByBookingAmount(int bookingAmount);
        List<int> GetBookingAmountsSorted();
        #endregion

    }
}
