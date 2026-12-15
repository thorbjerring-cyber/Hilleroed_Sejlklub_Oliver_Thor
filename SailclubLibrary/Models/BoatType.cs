using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Models
{
    public class BoatType
    {
        #region Properties
        public string Name { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }
        #endregion
        #region Constructor
        public BoatType(string name, double length, double width, double height, double weight)
        {
            Name = name;
            Length = length;
            Width = width;
            Height = height;
            Weight = weight;
        }
        #endregion
        #region Methods
        public override string ToString()
        {
            return $"Name: {Name}, Length: {Length}, Width {Width}, Height: {Height}, Weight {Weight}";
        }
        #endregion
    }
}
