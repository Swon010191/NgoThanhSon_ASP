using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BKT2.Datas;
using BKT2.Models;

namespace BKT2.Controllers
{
    public class DoctorController : Controller
    {
        // GET: DoctorController
        public ActionResult Index(int page=1)
        {
            const int pageSize = 20;
            var totalItems = SeedData.Doctors.Count;
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            page = Math.Max(page, 1);
            page = Math.Min(page, totalPages);

            var doctors = SeedData.Doctors
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(doctors);
        }

        // GET: CategoryController/Details/5
        public ActionResult Details(int id)
        {
            var doctor = SeedData.Doctors.FirstOrDefault(c => c.DoctorID == id);
            if (doctor == null)
            {
                return NotFound();
            }
            return View(doctor);
        }

        // GET: DoctorController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DoctorController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([FromForm] Doctor doctor)
        {
            int maxId = SeedData.Doctors.Max(c => c.DoctorID);
            doctor.DoctorID = maxId + 1;

            if (ModelState.IsValid)
            {
                SeedData.Doctors.Add(doctor);
                return RedirectToAction(nameof(Index));
            }

            return View(doctor);
        }

        // GET: DoctorController/Edit/5
        public ActionResult Edit(int id)
        {
            var doctor = SeedData.Doctors.FirstOrDefault(c => c.DoctorID == id);
            if (doctor == null)
            {
                return NotFound();
            }
            return View(doctor);
        }

        // POST: DoctorController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([FromForm] Doctor doctor)
        {
            var existingCategory = SeedData.Doctors.FirstOrDefault(c => c.DoctorID == doctor.DoctorID);
            if (existingCategory == null)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                existingCategory.Name = doctor.Name;
                existingCategory.Specialty = doctor.Specialty;
                existingCategory.Experience = doctor.Experience;
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View(doctor);
            }
        }

        // GET: DoctorController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: DoctorController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
