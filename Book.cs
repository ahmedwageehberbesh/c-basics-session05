using System;
using System.Collections.Generic;
using System.Text;

namespace Session05_Assignment
{
    internal class Book
    {
        private string password = "secret";

        internal int copiesInStock = 5;
        public String Title { get; set; }

        public Genre Genre { get; set; }
    }
}
