using SailclubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace SailclubLibrary.Models
{
    public class Booking : IBooking
    {
        #region Instance Fields
        private static int idCounter = 1;
        #endregion

        #region Constructor
        public Booking(IMember member, IBoat boat, string destination, int startDay, int startHour, int endDay, int endHour)
        {
            Member = member;
            Boat = boat;
            Destination = destination;
            Concluded = false;
            TimeStart = new DateTime(2026, 12, startDay, startHour, 0, 0);
            TimeEnd = new DateTime(2026,12,endDay,endHour,0,0);  //måske skal der tænkes lidt omkring årstal og måned
            //måske skal man have en exception hvis man laver en end time der er før starttime eller hvis booking tidsrummet ender med at være for småt eller sådan noget
            BookingId = idCounter++;

            member.AmountOfBookings++;
            boat.AmountOfBookings++;
            
        }

        #endregion 

        #region Properties //nogle grasp kriterier kan komme ind over her
        public int BookingId { get; }
        public IMember Member { get; set; }
        public IBoat Boat { get ; set ; }
        public string Destination { get ; set; }
        public DateTime TimeStart { get; set; }
        public DateTime TimeEnd { get ; set ; }
        public bool IsActive
        {
            get
            {
                if (DateTime.Compare(DateTime.Now,TimeStart) >0 && DateTime.Compare(DateTime.Now,TimeEnd) < 0)
                {
                    return true;
                }
                return false;
            }
        }
        public bool IsExpired
        {
            get
            {
                if (DateTime.Compare(DateTime.Now,TimeEnd) > 0 && Concluded == false)

                {
                    return true;
                }
                return false;
            }
        }
        public bool IsUpcoming
        {
            get
            {
                if (DateTime.Compare(DateTime.Now,TimeStart) < 0)
                {
                    return true;
                }
                return false;
            }
        }


        public bool IsEnded
        {
            get
            {
                if (DateTime.Compare(DateTime.Now, TimeEnd) > 0 && Concluded == true)
                {
                    return true;
                }
                return false;
            }
            
        }
        public bool Concluded { get; set; }

        #endregion  

        #region Methods
        public override string ToString()
        {
            return $"Id : {BookingId}, Concluded : {Concluded}, Member : {Member}, Boat {Boat}, Destination {Destination}, StartTime : {TimeStart}, EndTime : {TimeEnd}, IsActive : {IsActive}, IsExpired : {IsExpired}, IsUpcoming {IsUpcoming}, IsEnded : {IsEnded}";
        }
        #endregion

    }
}
