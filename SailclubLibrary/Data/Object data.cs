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
        static BoatCatalog _boatTypeCatalogue = new BoatCatalog();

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

            List<IBoat> _boats = new List<IBoat>();
            {
                IBoat b1 = new SailBoat("Slice of life", "Winner", "2003", europe, "DEN1842");
                IBoat b2 = new MotorBoat("The Leviathan", "LM24", "2008", longKeeledMotorailer, 16);
                IBoat b3 = new SailBoat("Andromeda", "Bahia", "2011", laser, "DEN1457");
                IBoat b4 = new SailBoat("Noah's Ark", "Devoti", "2348 f.Kr", optimist, "DEN1");
                IBoat b5 = new SailBoat("Simo", "Skipper", "1905", snipe, "DEN1939");
            }





            return _boats;
        }


    }
}
