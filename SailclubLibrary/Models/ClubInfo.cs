using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SailclubLibrary.Models
{
    public sealed class ClubInfo
    {
        #region Instance Fields
        private static ClubInfo theInstance = null;
        #endregion
        #region Constructor
        private ClubInfo() 
        {
            Name = "Hillerødsejlklub";
            About = "Hillerød Sejlklub er dit samlingspunkt for jollesejlads. Vi byder alle velkommen – børn som voksne – der ønsker at nyde sejlsportens glæder. Hoved fokus er det sociale fællesskab og muligheden for komme ud at sejle på den fantastiske sø:";
            Address = "Krostien 11 3480 Fredensborg";
            Email = "hillerodsejl@gmail.com";
            ChairmanName = "Niels Henrik Meedom";
            ChairmanMobile = "+45 31 65 98 82";
            FoundedYear = "1970";


        }
        #endregion
        #region Properties
        public string Name { get; set; }
        public string About { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string ChairmanName { get; set; }
        public string ChairmanMobile { get; set; }
        public string FoundedYear { get; set; }
        #endregion
        #region Methods
        public static ClubInfo getInstance()
        {
            if (theInstance == null)
            {
                theInstance = new ClubInfo();
            }
            return theInstance;
        }
        public override string ToString()
        {
            return $"Name: {Name}\n" + $"About: {About}\n" + $"Address: {Address}\n" + $"Email: {Email}\n" + $"Chairman name: {ChairmanName}\n" + $"Chairman mobile: {ChairmanMobile}\n" + $"Founded year: {FoundedYear}";
        }
        #endregion
    }
}
