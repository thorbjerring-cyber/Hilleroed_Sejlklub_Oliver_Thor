using System;
using System.Collections.Generic;
using System.Text;
using SailclubLibrary.Models;
namespace SailclubLibrary.Services
{
    public class BoatCatalog
    {
        private List<BoatType> _boatTypes;

        public BoatCatalog()
        {
            _boatTypes = new List<BoatType>();

            AddBoatType(new BoatType("Optimist", "Length: 2.30 m Width: 1.13 m Height: 2.35 m Weight 45 kg"));

            AddBoatType(new BoatType("Laser", "Length: 4.23 m Width: 1.37 m Height: 6.46 m Weight 59 kg"));
            AddBoatType(new BoatType("Europe", "Length: 3.35 m Width: 1.38 m Height: 4.9 m Weight 60 kg"));
            AddBoatType(new BoatType("Snipe", "Length: 4.72 m Width: 1.52 m Height: 6.5 m Weight 172.8 kg"));
            AddBoatType(new BoatType("Long-Keeled-Motorsailer", "Length: 9.5 m Width: 3.2m Height: 13 m Weight 5500 kg"));
        }

        public void AddBoatType(BoatType boatType)
        {
            _boatTypes.Add(boatType);
        }

        public BoatType GetBoatType(string name)
        {
            foreach (BoatType boatType in _boatTypes)
            {
                if (boatType.Name == name)
                {
                    return boatType;
                }
            }
            return null;
        }

        public List<BoatType> GetAllBoatTypes()
        {
            return new List<BoatType>(_boatTypes);
        }

    }
}
