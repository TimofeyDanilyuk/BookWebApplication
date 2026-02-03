using BookWebApplication.Models;
using BookWebApplication.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BookWebApplication.Controllers.BookStores
{
    public class BookStoresController : Controller
    {
        private BooksTestDbEntities db = new BooksTestDbEntities();

        public ActionResult Index()
        {
            var stores = db.Stores.ToList();
            var books = db.Books.ToList();

            ViewBag.Stores = stores;

            var model = books.Select(b => new BookStoreViewModel
            {
                BookId = b.Id,
                BookTitle = b.Title,
                StoreQuantities = stores.ToDictionary(
                    s => s.Id,
                    s => db.BookStores
                        .Where(bs => bs.BookId == b.Id && bs.StoreId == s.Id)
                        .Select(bs => bs.Quantity)
                        .FirstOrDefault()
                )
            }).ToList();

            return View(model);
        }

        [HttpPost]
        public ActionResult Save(List<BookStoreViewModel> model)
        {
            try
            {
                foreach (var book in model)
                {
                    foreach (var storeEntry in book.StoreQuantities)
                    {
                        int storeId = storeEntry.Key;
                        int quantity = storeEntry.Value;

                        var existing = db.BookStores
                                         .FirstOrDefault(bs => bs.BookId == book.BookId && bs.StoreId == storeId);

                        if (existing != null)
                        {
                            existing.Quantity = quantity;
                        }
                        else
                        {
                            db.BookStores.Add(new Models.BookStores
                            {
                                BookId = book.BookId,
                                StoreId = storeId,
                                Quantity = quantity
                            });
                        }
                    }
                }

                db.SaveChanges();

                return Json(new { success = true, message = "Данные успешно сохранены!" });
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = "Произошла ошибка при сохранении." });
            }
        }
    }
}