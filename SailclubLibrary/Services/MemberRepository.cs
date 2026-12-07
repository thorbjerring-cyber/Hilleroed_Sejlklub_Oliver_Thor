using SailclubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Services
{
    public class MemberRepository : IMemberRepository
    {
        private Dictionary<string,IMember> _memberDictionary;

        public MemberRepository()
        {
            _memberDictionary = new Dictionary<string, IMember>();
        }
        public int Count
        {
            get{ return _memberDictionary.Count; }
        }


        public void AddMember(IMember member)
        {
            if (GetMemberByMobile != null)
            {
                _memberDictionary.Add(member.Mobile, member);
            }
        }

        public List<IMember> GetAll()
        {
            return _memberDictionary.Values.ToList();
        }

        public IMember GetMemberByMobile(string mobile)
        {
            foreach (IMember member in _memberDictionary.Values)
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
            return SortByMostBooked()[_memberDictionary.Count];
        }

        public void PrintAllMembers()
        {
            foreach (IMember member in _memberDictionary.Values)
            {
                Console.WriteLine(member);
            }
        }

        public void RemoveMemberByMobile(string mobile)
        {
            _memberDictionary.Remove(mobile);
        }

        public List<IMember> SortByMostBooked() //work in progress
        {
            List<IMember> workingList = new List<IMember>(_memberDictionary.Values);
            int n = _memberDictionary.Count();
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
            IMember memberToBeUpdated = _memberDictionary[mobile];
            memberToBeUpdated.Mail = mail;
            memberToBeUpdated.BoatSpace = boatSpace;
            memberToBeUpdated.City = city;
            memberToBeUpdated.Name = name;

        }
    }
}
