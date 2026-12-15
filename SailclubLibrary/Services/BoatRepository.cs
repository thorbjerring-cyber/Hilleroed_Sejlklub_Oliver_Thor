using SailclubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using SailclubLibrary.Exceptions;
using SailclubLibrary.Models;

namespace SailclubLibrary.Services
{
    public class BoatRepository : IBoatRepository
    {
        #region Instance Fields
        private List<IBoat> _boatList;

        #endregion

        #region Constructor
        public BoatRepository()
        {
            _boatList = new List<IBoat>();
        }
        public BoatRepository( List<IBoat> boatListData)
        {
            _boatList = boatListData;
        }
        #endregion

        #region Properties

        public int Count { get { return _boatList.Count; } }

        #endregion

        #region Methods

        public void AddBoat(IBoat boat)
        {
            foreach(IBoat boatElement in _boatList)
            {
                if (boatElement.BoatName == boat.BoatName)
                {
                    throw new BoatNameExist("This boat already exists");
                }
                
            }
            _boatList.Add(boat);
        }

        public List<IBoat> GetAll()
        {
            return new List<IBoat>(_boatList);
        }

        public IBoat GetBoatBySailNumber(string sailNumber)
        {
            foreach (SailBoat item in _boatList)
            {
                if (item.SailNumber == sailNumber)
                {
                    return item;
                }
            }
            return null;
        }

        public void RemoveBoat(IBoat boat)
        {
            _boatList.Remove(boat);
        }
        public void PrintAllBoats()
        {
            foreach (IBoat boat in _boatList)
            {
                Console.WriteLine(boat);
            }
        }

        public void UpdateBoat(IBoat oldBoat, IBoat newBoat)
        {
          
            newBoat.Id = oldBoat.Id;

            _boatList[_boatList.IndexOf(oldBoat)] = newBoat;
            //_boatList[_boatList.IndexOf(oldBoat)].Id = keepId;
            //teste igennem
        }


        public List<int> GetBookingAmountsSorted()
        {
            List<int> workingList = new List<int>();
            foreach (IBoat boat in _boatList)
            {
                workingList.Add(boat.AmountOfBookings);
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

        public List<IBoat> GetMembersByBookingAmount(int bookingAmount)
        {
            List<IBoat> toBeReturned = new List<IBoat>();

            foreach (IBoat boat in _boatList)
            {
                if (boat.AmountOfBookings == bookingAmount)
                {
                    toBeReturned.Add(boat);
                }
            }
            return toBeReturned;
        }

        public IBoat GetBoatByBoatName(string name)
        {
            foreach (IBoat boat in _boatList)
            {
                if (boat.BoatName == name)
                {
                    return boat;
                }
            }
            return null;
        }
        #endregion
    }
}
