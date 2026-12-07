using SailclubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Services
{
    public class BoatRepository : IBoatRepository
    {
        private List<IBoat> _boatList;
        public BoatRepository()
        {
            
        }

        public int Count { get; }

        public void AddBoat(IBoat boat)
        {
            throw new NotImplementedException();
        }

        public List<IBoat> GetAll()
        {
            throw new NotImplementedException();
        }

        public IBoat GetBoatBySailNumber(string sailNumber)
        {
            throw new NotImplementedException();
        }

        public void RemoveBoat(IBoat boat)
        {
            throw new NotImplementedException();
        }
    }
}
