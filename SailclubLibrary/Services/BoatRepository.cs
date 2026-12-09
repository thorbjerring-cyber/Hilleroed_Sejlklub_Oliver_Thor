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
        #region instance fields
        private List<IBoat> _boatList;

        #endregion

        #region constructor
        public BoatRepository()
        {
            _boatList = new List<IBoat>();
        }

        #endregion

        #region properties

        public int Count { get; }

        #endregion

        #region methods

        public void AddBoat(IBoat boat)
        {
            if (_boatList.Contains(GetBoatBySailNumber(boat.SailNumber)))
            {
                throw new BoatSailNumberExist("This boat already exists");
            }
            _boatList.Add(boat);
        }

        public List<IBoat> GetAll()
        {
            return new List<IBoat>(_boatList);
        }

        public IBoat GetBoatBySailNumber(string sailNumber)
        {
            foreach (IBoat item in _boatList)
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
            
        }

        public List<IMember> SortByMostBooked()
        {
            throw new NotImplementedException();
        }

        public List<IMember> GetBoatsWithMostBookings()
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
