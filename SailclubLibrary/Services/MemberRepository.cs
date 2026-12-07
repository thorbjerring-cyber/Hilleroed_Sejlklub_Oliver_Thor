using SailclubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Services
{
    internal class MemberRepository : IMemberRepository
    {
        private Dictionary<string,IMember> _MemberDictionary;

        public MemberRepository()
        {
            _MemberDictionary = new Dictionary<string, IMember>();
        }
        public int Count
        {
            get{ return _MemberDictionary.Count; }
        }


        public void AddMember(IMember member)
        {
            if (GetMemberByMobile != null)
            {
                _MemberDictionary.Add(member.Mobile, member);
            }
        }

        public List<IMember> GetAll()
        {
            return new List<IMember>(_MemberDictionary.Values);
        }

        public IMember GetMemberByMobile(string mobile)
        {
            foreach (IMember member in _MemberDictionary.Values)
            {
                if (member.Mobile == mobile)
                {
                    return member;
                }
                
            }
            return null;
        }

        public IMember GetMemberWithMostBookings() //work in progress
        {
            return SortByMostBooked()[_MemberDictionary.Count];
        }

        public void PrintAllMembers()
        {
            foreach (IMember member in _MemberDictionary.Values)
            {
                Console.WriteLine(member);
            }
        }

        public void RemoveMemberByMobile(string mobile)
        {
            _MemberDictionary.Remove(mobile);
        }

        public List<IMember> SortByMostBooked() //work in progress
        {
            List<IMember> workingList = new List<IMember>(_MemberDictionary.Values);
            int n = _MemberDictionary.Count();
            bool swapped = false;
            foreach (IMember member in workingList)
                if (swapped == false)
                {

                    for (int i = 0; i < n - 2; i++)
                    {



                        if (workingList[i].AmountOfBookings > workingList[i + 1].AmountOfBookings)
                        {
                            int holder = workingList[i].AmountOfBookings;
                            workingList[i].AmountOfBookings = workingList[i + 1].AmountOfBookings;
                            workingList[i + 1].AmountOfBookings = holder;
                            swapped = true;
                        }



                    }
                }
            return workingList;
        }

        public void UpdateMemberDetails(string mobile,string mail, string boatSpace, string city, string name)
        {
            IMember memberToBeUpdated = GetMemberByMobile(mobile);
            memberToBeUpdated.Mail = mail;
            memberToBeUpdated.BoatSpace = boatSpace;
            memberToBeUpdated.City = city;
            memberToBeUpdated.Name = name;

        }
    }
}
