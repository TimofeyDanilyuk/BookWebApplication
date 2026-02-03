using BookWebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BookWebApplication.Controllers.Stores
{
    public class StoresController : Controller
    {
        private BooksTestDbEntities db = new BooksTestDbEntities();

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Models.Stores store)
        {
            try
            {
                bool exists = db.Stores.Any(s => s.Name == store.Name && s.Address == store.Address);

                if (exists)
                {
                    return Json(new { success = false, message = "Магазин с таким названием и адресом уже существует" });
                }

                db.Stores.Add(store);
                db.SaveChanges();

                return Json(new { success = true, message = "Магазин успешно добавлен!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Произошла ошибка при сохранении." });
            }
        }

        [HttpGet]
        public JsonResult IsStoreExists(string name, string address)
        {
            bool exists = db.Stores.Any(s => s.Name == name && s.Address == address);
            return Json(new { isValid = !exists }, JsonRequestBehavior.AllowGet);
        }
    }
}