using SailclubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Services
{
    public class MemberRepository : IMemberRepository
    {
        #region Instance Fields
        private Dictionary<string,IMember> _memberDictionary;
        #endregion

        #region Constructor
        public MemberRepository()
        {
            _memberDictionary = new Dictionary<string, IMember>();
        }
        public MemberRepository(Dictionary<string, IMember> memberDictionaryData)
        {
            _memberDictionary = memberDictionaryData;
        }
        #endregion

        #region Properties
        public int Count
        {
            get{ return _memberDictionary.Count; }
        }
        #endregion

        #region Methods

        public void AddMember(IMember member)
        {
            if (GetMemberByMobile(member.Mobile) == null)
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

        public List<int> GetBookingAmountsSorted() 
        {
            List<int> workingList = new List<int>();
            foreach (IMember member in _memberDictionary.Values)
            {
                workingList.Add(member.AmountOfBookings);
            }
            int n = workingList.Count;
            bool swapping = true;


                while (swapping == true)
                {
                    for (int i = 0; i < n - 1; i++)
                    {
                        if (workingList[i] > workingList[i + 1])
                        {
                            int holder = workingList[i + 1];
                            workingList[i + 1] = workingList[i];
                            workingList[i] = holder;
                            swapping = true;
                        
                        }
                    else swapping = false;

                    
                    }
                }

            return workingList;




        }

        public List<IMember> GetMembersByBookingAmount(int bookingAmount)
        {
            List<IMember> toBeReturned = new List<IMember>();

            foreach (IMember member in _memberDictionary.Values)
            {
                if (member.AmountOfBookings == bookingAmount)
                {
                    toBeReturned.Add(member);
                }
            }
            return toBeReturned;
        }

        public void UpdateMemberDetails(string mobile,string mail, string boatSpace, string city, string name)
        {
            IMember memberToBeUpdated = _memberDictionary[mobile];
            memberToBeUpdated.Mail = mail;
            memberToBeUpdated.BoatSpace = boatSpace;
            memberToBeUpdated.City = city;
            memberToBeUpdated.Name = name;

        }









        #endregion
    }
}
