using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookWebApplication.ViewModels
{
    public class BookStoreViewModel
    {
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public Dictionary<int, int> StoreQuantities { get; set; }
    }
}