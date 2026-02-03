using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookWebApplication.ViewModels
{
    public class BookSearchResultViewModel
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public string ISBN { get; set; }
        public int TotalQuantity { get; set; }
    }
}