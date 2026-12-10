using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IBoatRepository
    {
        #region properties
        int Count { get; }
        #endregion

        #region methods
        List<IBoat> GetAll();
        void AddBoat(IBoat boat);
        IBoat GetBoatBySailNumber(string sailNumber);
        void RemoveBoat(IBoat boat);
        void PrintAllBoats();

        void UpdateBoat(IBoat oldBoat, IBoat newBoat);


        List<int> GetBookingAmountsSorted();
        List<IMember> GetMembersByBookingAmounts(int bookingAmount);
        #endregion
    }
}
