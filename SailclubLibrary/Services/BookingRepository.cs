using SailclubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Services
{
    public class BookingRepository : IBookingRepository
    {
        #region Instance Fields
        private List<IBooking> _bookingList;
        #endregion


        #region Constructor
        public BookingRepository()
        {
            _bookingList = new List<IBooking>();
        }
        public BookingRepository(List<IBooking> bookingListData)
        {
            _bookingList = bookingListData;
        }
        #endregion


        #region Methods

        public void AddBooking(IBooking booking)
        {
            _bookingList.Add(booking);
            //overvej at checke hvis flere bookinger indeholder sammen båd / medlem på samme tidspunkt og kast exception
        }

        public List<IBooking> GetActive()
        {
            List<IBooking> activeBookings = new List<IBooking>();
            foreach (IBooking booking in _bookingList)
            {
                if (booking.IsActive == true)
                {
                    activeBookings.Add(booking);
                }
            }
            return activeBookings;
        }

        public List<IBooking> GetAll()
        {
            return new List<IBooking>(_bookingList);
            //laver en ny liste som kopiere booking list, returnerer IKKE den originale liste
            

        }

        public IBooking GetBookingByBookingId(int id)
        {
            foreach (IBooking booking in _bookingList)
            {
                if (booking.BookingId == id)
                {
                    return booking;
                }
            }
            return null;
        }

        public List<IBooking> GetBookingsByBoat(IBoat boat) //check navne?
        {
            List<IBooking> bookingsWithBoat = new List<IBooking>();
            foreach (IBooking booking in _bookingList)
            {
                if (booking.Boat.BoatName == boat.BoatName)
                {
                    bookingsWithBoat.Add(booking);
                }
            }
            return bookingsWithBoat;
        }

        public List<IBooking> GetBookingsByMember(IMember member) //check mobil? mulige problemer med at sammenligne 2 objekter
        {
            List<IBooking> bookingsWithMember = new List<IBooking>();
            foreach (IBooking booking in _bookingList)
            {
                if (booking.Member.Mobile == member.Mobile)
                {
                    bookingsWithMember.Add(booking);
                }
            }
            return bookingsWithMember;
        }

        public List<IBooking> GetEnded()
        {
            List<IBooking> endedBookings = new List<IBooking>();
            foreach (IBooking booking in _bookingList)
            {
                if (booking.IsEnded == true)
                {
                    endedBookings.Add(booking);
                }
            }
            return endedBookings;
        }

        public List<IBooking> GetExpired()
        {
            List<IBooking> expiredBookings = new List<IBooking>();
            foreach (IBooking booking in _bookingList)
            {
                if (booking.IsExpired == true)
                {
                    expiredBookings.Add(booking);
                }
            }
            return expiredBookings;
        }

        public List<IBooking> GetUpcoming()
        {
            List <IBooking> upcomingBookings = new List<IBooking>();
            foreach (IBooking booking in _bookingList)
            {
                if (booking.IsUpcoming == true)
                {
                    upcomingBookings.Add(booking);
                }
            }
            return upcomingBookings;
        }  //der er efterhånded fire metoder der ligner meget hindanden. disse kan sikkert laves om til noget meget smartere og kortere.
        //dont repeat yourself
        //ikke i overenstemmelse med dry princippet (vi gentager næsten det samme mange gange)

        public void PrintAll()
        {
           foreach (IBooking booking in _bookingList)
            {
                Console.WriteLine(booking);
            }
        }

        public void RemoveBookingByBooking(IBooking booking)
        {
            if (GetBookingByBookingId(booking.BookingId) != null)
            {
                _bookingList.Remove(booking);
            }
        }


        public void UpdateBookingByBooking(IBooking oldBooking, IBooking newBooking)
        {
            if (GetBookingByBookingId(oldBooking.BookingId) != null)
            {
                oldBooking = newBooking;
                //måske kan der være noget man ikke skal kunne ændre på den gamle booking?
            }
        }
        #endregion
    }
}
