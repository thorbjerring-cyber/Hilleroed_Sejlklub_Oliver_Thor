using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IBoatRepository
    {
        int Count { get; }
        List<IBoat> GetAll();
        void AddBoat(IBoat boat);
        IBoat GetBoatBySailNumber(string sailNumber);
        void RemoveBoat(IBoat boat);
        void PrintAllBoats();

        void UpdateBoat(IBoat oldBoat, IBoat newBoat);


        List<IMember> SortByMostBooked();
        List<IMember> GetBoatsWithMostBookings();
    }
}
