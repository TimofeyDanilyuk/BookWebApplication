using BookWebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BookWebApplication.Controllers
{
    public class BooksController : Controller
    {
        private BooksTestDbEntities db = new BooksTestDbEntities();

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Books book)
        {
            try
            {
                bool isbnExists = db.Books.Any(b => b.ISBN == book.ISBN);

                if (isbnExists)
                {
                    return Json(new { success = false, message = "Книга с таким ISBN уже существует" });
                }

                db.Books.Add(book);
                db.SaveChanges();

                return Json(new { success = true, message = "Книга успешно добавлена!" });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Произошла ошибка при сохранении." });
            }
        }

        [HttpGet]
        public JsonResult IsIsbnExists(string isbn)
        {
            bool exists = db.Books.Any(b => b.ISBN == isbn);
            return Json(!exists, JsonRequestBehavior.AllowGet);
        }
    }
}