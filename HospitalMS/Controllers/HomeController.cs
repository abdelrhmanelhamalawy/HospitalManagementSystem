using HospitalMS.Data;
using HospitalMS.Models;
using HospitalMS.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using static System.Net.WebRequestMethods;

namespace HospitalMS.Controllers
{
    public class HomeController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public ViewResult BookAppointment(FilterDoctors doctor)
        {
          var  doctors = _context.Doctors.AsQueryable();
            if (doctor.Name != null)
            {
                doctors = doctors.Where(d=>d.Name.Contains(doctor.Name)) ;
                ViewBag.DoctorName = doctor.Name ;
            }
            if (doctor.Specialization != null)
            {
                doctors = doctors.Where(d => d.Specialization.Contains(doctor.Specialization));
                ViewBag.DoctorSpecialization = doctor.Specialization;
            }
            ViewBag.Totalpages = (int)Math.Ceiling(doctors.Count() / 3.0);
            ViewBag.currentpage = doctor.Page;
            doctors = doctors.OrderBy(d=>d.Id).Skip((doctor.Page-1)*3).Take(3);
            return View(doctors.ToList());
        }
        public ViewResult AllAppointments()
        {
            var allAppointment = _context.Appoinments.Include(a=>a.doctors).AsQueryable();

            
            return View(allAppointment.ToList());
        }
        public ViewResult MakeAppointments(int id)
        {
            
            var doctorname = _context.Doctors.FirstOrDefault(d => d.Id == id);
            

            return View(doctorname);
        }
        [HttpPost]

        public IActionResult Create(Appoinments appointment)
        {
            var doctors = _context.Doctors.FirstOrDefault(d=>d.Id==appointment.DoctorId);
            var exist = _context.Appoinments.Any(a=>a.DoctorId== appointment.DoctorId && a.Time ==appointment.Time && a.Date == appointment.Date);
            if (exist)
            {
                ViewBag.ErrorMessage = "This time slot is already booked for this doctor.";
                return View("MakeAppointments",doctors);
            }
            else
            {
            _context.Appoinments.Add(appointment);
            _context.SaveChanges();

            return RedirectToAction("AllAppointments");

            }

        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


    }
}
