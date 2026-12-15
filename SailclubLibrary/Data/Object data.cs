using SailclubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using SailclubLibrary.Services;
using SailclubLibrary.Models;

namespace SailclubLibrary.Data
{
    public static class ObjectData
    {
        #region Instance Fields
        static BoatCatalog _boatTypeCatalogue = new BoatCatalog();
        #endregion
        #region Methods

        static public List<IBoat> BoatData()
        {
            // Opretter et katalog med bådtyper
            BoatCatalog catalog = new BoatCatalog();


            // Henter bådtyper fra kataloget
            BoatType optimist = catalog.GetBoatType("Optimist");
            BoatType laser = catalog.GetBoatType("Laser");
            BoatType europe = catalog.GetBoatType("Europe");
            BoatType snipe = catalog.GetBoatType("Snipe");
            BoatType longKeeledMotorailer = catalog.GetBoatType("Long-Keeled-Motorsailer");

            IBoat b1 = new SailBoat("Slice of life", "Winner", "2003", europe, "DEN1842");
            IBoat b2 = new MotorBoat("The Leviathan", "LM24", "2008", longKeeledMotorailer, 16);
            IBoat b3 = new SailBoat("Andromeda", "Bahia", "2011", laser, "DEN1457");
            IBoat b4 = new SailBoat("Noah's Ark", "Devoti", "2348 f.Kr", optimist, "DEN1");
            IBoat b5 = new SailBoat("Simo", "Skipper", "1905", snipe, "DEN1939");

            List<IBoat> _boats = new List<IBoat>()
            {
            { b1},
            { b2},
            { b3},
            { b4},
                {b5 },
             }
            ;





            return _boats;
        }

        static public Dictionary<string, IMember> MemberData()
        {
            IMember m1 = new Member("Thor", "12121212", "ThorBJ@Gmail.com", "Roskilde", "A23");
            IMember m2 = new Member("Charlotte", "13131313", "Charletan@gmail.com", "Ballerup", "E31");
            IMember m3 = new Member("Carina", "14141414", "SnotDum@outlook.com", "Skovlund", "D12");
            IMember m4 = new Member("Muhammed", "15151515", "Muha@yahoomail.com", "Hellerup", "A4");
            Dictionary<string, IMember> _members = new Dictionary<string, IMember>()
            {
            { "12121212", m1},
            { "13131313", m2 },
            { "14141414", m3 },
            { "15151515", m4}
            };


            return _members;
            
        }
        #endregion
    }
}
