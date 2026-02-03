using BookWebApplication.Models;
using BookWebApplication.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BookWebApplication.Controllers
{
    public class SearchController : Controller
    {
        private BooksTestDbEntities db = new BooksTestDbEntities();

        public ActionResult Index(string query)
        {
            var result = db.Books
                .Where(b =>
                    b.Title.Contains(query) ||
                    b.Author.Contains(query) ||
                    b.Genre.Contains(query) ||
                    b.ISBN.Contains(query)
                )
                .Select(b => new BookSearchResultViewModel
                {
                    Title = b.Title,
                    Author = b.Author,
                    Genre = b.Genre,
                    ISBN = b.ISBN,
                    TotalQuantity = b.BookStores.Sum(bs => (int?)bs.Quantity) ?? 0
                })
                .ToList();

            return View(result);
        }
    }
}