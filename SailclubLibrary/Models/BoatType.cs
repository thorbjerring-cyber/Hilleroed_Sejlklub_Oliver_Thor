using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Models
{
    public class BoatType
    {
        public string Name { get; set; }

        public string Size { get; set; }

        public BoatType(string name, string size)
        {
            Name = name;
            Size = size;
        }
        public override string ToString()
        {
            return $"Name: {Name}, Size: {Size}";
        }
    }
}
