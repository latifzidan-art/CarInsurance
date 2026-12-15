using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using CarInsurance.Models;

namespace CarInsurance.Controllers
{
    public class InsureeController : Controller
    {
        // One context for the whole controller, disposed of at the bottom
        private InsuranceEntities db = new InsuranceEntities();

        // GET: Insuree
        public ActionResult Index()
        {
            return View(db.Insurees.ToList());
        }

        // GET: Insuree/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Insuree insuree = db.Insurees.Find(id);

            if (insuree == null)
            {
                return HttpNotFound();
            }

            return View(insuree);
        }

        // GET: Insuree/Create
        // Shows the blank quote form
        public ActionResult Create()
        {
            return View();
        }

        // POST: Insuree/Create
        // Runs when the form is submitted
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType,Quote")] Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                // Work out the price before saving, because the user never
                // types a quote in themselves
                insuree.Quote = CalculateQuote(insuree);

                db.Insurees.Add(insuree);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(insuree);
        }

        // Works out the monthly quote from the rules in the assignment
        private decimal CalculateQuote(Insuree insuree)
        {
            // every quote starts at $50 a month
            decimal quote = 50m;

            // Age bracket. Using if / else if / else means every possible age
            // lands in exactly one bracket, with no gaps and nobody charged
            // twice.
            int age = GetAge(insuree.DateOfBirth);
            if (age <= 18)
                quote += 100m;
            else if (age <= 25)      // 19 through 25
                quote += 50m;
            else                     // 26 and over
                quote += 25m;

            // Older and newer cars both cost more
            if (insuree.CarYear < 2000) quote += 25m;
            if (insuree.CarYear > 2015) quote += 25m;

            // Porsche surcharge, with an extra hit for the 911 Carrera.
            // The model check sits inside the make check, so a "911 Carrera"
            // of some other make is not charged for it.
            if (string.Equals(insuree.CarMake, "Porsche", StringComparison.OrdinalIgnoreCase))
            {
                quote += 25m;

                if (string.Equals(insuree.CarModel, "911 Carrera", StringComparison.OrdinalIgnoreCase))
                    quote += 25m;
            }

            // $10 for each speeding ticket
            quote += insuree.SpeedingTickets * 10m;

            // The percentages go on last so they apply to everything above
            if (insuree.DUI) quote *= 1.25m;
            if (insuree.CoverageType) quote *= 1.5m;

            return quote;
        }

        // Age in whole years, backing one off if the birthday has not
        // happened yet this year
        private int GetAge(DateTime dateOfBirth)
        {
            int age = DateTime.Today.Year - dateOfBirth.Year;

            if (dateOfBirth.Date > DateTime.Today.AddYears(-age)) age--;

            return age;
        }

        // GET: Insuree/Admin
        // The page for staff, listing every quote that has been issued
        public ActionResult Admin()
        {
            return View(db.Insurees.ToList());
        }

        // GET: Insuree/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Insuree insuree = db.Insurees.Find(id);

            if (insuree == null)
            {
                return HttpNotFound();
            }

            return View(insuree);
        }

        // POST: Insuree/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType,Quote")] Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                // Recalculate, otherwise an edited car or age would keep the
                // old price
                insuree.Quote = CalculateQuote(insuree);

                db.Entry(insuree).State = EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(insuree);
        }

        // GET: Insuree/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Insuree insuree = db.Insurees.Find(id);

            if (insuree == null)
            {
                return HttpNotFound();
            }

            return View(insuree);
        }

        // POST: Insuree/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Insuree insuree = db.Insurees.Find(id);

            db.Insurees.Remove(insuree);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Closes the database connection when the controller is finished with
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
