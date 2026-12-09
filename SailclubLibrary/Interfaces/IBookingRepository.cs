using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IBookingRepository
    {
        #region methods
        List<IBooking> GetAll();

        void PrintAll();
        List<IBooking> GetActive();
        


        List<IBooking> GetExpired();

        List<IBooking> GetEnded();
        List<IBooking> GetUpcoming();

        List<IBooking> GetBookingsByMember(IMember member);

        List<IBooking> GetBookingsByBoat(IBoat boat);

        IBooking GetBookingByBookingId(int id);
        void AddBooking(IBooking booking);
        void RemoveBookingByBooking(IBooking booking);

        void UpdateBookingByBooking(IBooking oldBooking, IBooking newBooking);
        #endregion





    }
}
