using C__Basics_Session02;
using System;
using System.Collections.Generic;
using System.Text;

namespace C__Basics_Session05
{
    #region Genre Enum
    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }
    #endregion

    #region Book Class

    internal class Book
    {
        
            // Private Field
            private string password = "secret";

            // Internal Field
            internal int copiesInStock = 5;

            // Public Field
            public string Title;

            // Genre Property
            public Genre Genre { get; set; }
        
    }
    #endregion

}
