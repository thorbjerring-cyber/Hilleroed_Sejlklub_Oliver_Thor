using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SailclubLibrary.Models
{
    public sealed class Blog
    {
        private static Blog theInstance = null;
        private Blog() {}
        public static Blog getInstance()
        {
            if (theInstance == null)
            {
                theInstance = new Blog();
            }
            return theInstance;
        }
        public string Author { get; set; } //
        public string Description { get; set; }
        public DateTime PublishedDate{ get; set; }

        public override string ToString()
        {
            return $"Author: {Author}\n" + $"Published date: {PublishedDate}\n" + $"Description: {Description}";
        }
    }
}
