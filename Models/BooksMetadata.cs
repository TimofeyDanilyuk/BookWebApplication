using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BookWebApplication.Models
{
    public class BooksMetadata
    {
        [Display(Name = "Название книги")]
        public string Title { get; set; }

        [Display(Name = "Автор")]
        public string Author { get; set; }

        [Display(Name = "Жанр")]
        public string Genre { get; set; }

        [Display(Name = "ISBN")]
        public string ISBN { get; set; }
    }

    [MetadataType(typeof(BooksMetadata))]
    public partial class Books
    {
    }
}