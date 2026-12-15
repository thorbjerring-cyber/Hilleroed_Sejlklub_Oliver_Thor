using System;
using System.Collections.Generic;
using System.Text;
using SailclubLibrary.Models;
namespace SailclubLibrary.Services
{
    public class BoatCatalog
    {
        #region Instance Fields
        private List<BoatType> _boatTypes;
        #endregion
        #region Constructor
        public BoatCatalog()
        {
            _boatTypes = new List<BoatType>();

            AddBoatType(new BoatType("Optimist", 2.30, 1.13, 2.35, 45));
            AddBoatType(new BoatType("Laser", 4.23, 1.37, 6.46, 59));
            AddBoatType(new BoatType("Europe", 3.35, 1.38, 4.9, 60));
            AddBoatType(new BoatType("Snipe", 4.72, 1.52, 6.5, 172.8));
            AddBoatType(new BoatType("Long-Keeled-Motorsailer", 9.5, 3.2, 13, 5500));
        }
        #endregion
        #region Methods
        public void AddBoatType(BoatType boatType)
        {
            _boatTypes.Add(boatType);
        }

        public BoatType GetBoatType(string name)
        {
            foreach (BoatType boatType in _boatTypes)
            {
                if (boatType.Name.ToLower() == name.ToLower())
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
        #endregion
    }
}
