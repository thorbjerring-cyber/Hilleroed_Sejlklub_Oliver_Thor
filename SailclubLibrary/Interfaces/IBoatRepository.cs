using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IBoatRepository
    {
        #region Properties
        int Count { get; }
        #endregion

        #region Methods
        List<IBoat> GetAll();
        void AddBoat(IBoat boat);
        IBoat GetBoatBySailNumber(string sailNumber);

        IBoat GetBoatByBoatName(string name);
        void RemoveBoat(IBoat boat);
        void PrintAllBoats();

        void UpdateBoat(IBoat oldBoat, IBoat newBoat);


        List<int> GetBookingAmountsSorted();
        List<IBoat> GetMembersByBookingAmount(int bookingAmount);
        #endregion
    }
}
