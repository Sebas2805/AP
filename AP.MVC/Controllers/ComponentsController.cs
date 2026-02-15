using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using AP.Data;

namespace AP.MVC.Controllers
{
    public class ComponentsController : Controller
    {
        private ProductDBEntities db = new ProductDBEntities();

        // GET: Components
        public async Task<ActionResult> Index()
        {
            return View(await db.Components.ToListAsync());
        }

        // GET: Components/Details/5
        public async Task<ActionResult> Details(decimal id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Components components = await db.Components.FindAsync(id);
            if (components == null)
            {
                return HttpNotFound();
            }
            return View(components);
        }

        // GET: Components/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Components/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,name,content")] Components components)
        {
            if (ModelState.IsValid)
            {
                db.Components.Add(components);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(components);
        }

        // GET: Components/Edit/5
        public async Task<ActionResult> Edit(decimal id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Components components = await db.Components.FindAsync(id);
            if (components == null)
            {
                return HttpNotFound();
            }
            return View(components);
        }

        // POST: Components/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,name,content")] Components components)
        {
            if (ModelState.IsValid)
            {
                db.Entry(components).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(components);
        }

        // GET: Components/Delete/5
        public async Task<ActionResult> Delete(decimal id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Components components = await db.Components.FindAsync(id);
            if (components == null)
            {
                return HttpNotFound();
            }
            return View(components);
        }

        // POST: Components/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(decimal id)
        {
            Components components = await db.Components.FindAsync(id);
            db.Components.Remove(components);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
