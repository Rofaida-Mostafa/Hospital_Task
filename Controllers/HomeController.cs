using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebTask.Models;


namespace WebTask.Controllers
{
    public class HomeController : Controller
    {
        AppDBContext _context = new ();
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult BookAppointment(FilterVM filterVM, int page=1)
        {
            
            var doctors = _context.Doctors.AsQueryable();
            if (filterVM.DoctorName is not null)
            {
                doctors= doctors.Where(d => d.Name.Contains(filterVM.DoctorName));
                ViewBag.DoctorName = filterVM.DoctorName;
            }
            if (filterVM.Specialization is not null)
            {
                doctors = doctors.Where(doctors => doctors.Specialization.Contains(filterVM.Specialization));
                ViewBag.Specialization = filterVM.Specialization;
            }
            if(filterVM.DoctorId is not null)
            {
                doctors = doctors.Where(d => d.Id == filterVM.DoctorId);
                ViewBag.DoctorId = filterVM.DoctorId;
            }
            //Pagination
            double totalPages = Math.Floor(doctors.Count() / 2.0);
            int activePage = page;
            ViewBag.ActivePage = activePage;
            ViewBag.TotalPages = totalPages;

            doctors= doctors.Skip((activePage - 1) * 3).Take(3).AsQueryable();
            return View(doctors.ToList());
        }

        public IActionResult CompleteAppointment(int doctorId)
        {
            var doctor = _context.Doctors.Find(doctorId);
            if (doctor == null) return NotFound();

            ViewBag.DoctorName = doctor.Name;
            ViewBag.DoctorId = doctorId;

            // مواعيد نص ساعة من 5 لـ 8
            var availableSlots = new List<TimeSpan>();
            for (int hour = 17; hour <= 19; hour++)
            {
                availableSlots.Add(new TimeSpan(hour, 0, 0));
                availableSlots.Add(new TimeSpan(hour, 30, 0));
            }
            availableSlots.Add(new TimeSpan(20, 0, 0));

            ViewBag.AvailableSlots = availableSlots;
            return View();
        }

        [HttpPost]
        public IActionResult CompleteAppointment(int doctorId, string patientName, DateTime appointmentDate, TimeSpan appointmentTime)
        {
            // Check if appointment already exists
            var exists = _context.Appointments
                .Any(a => a.DoctorId == doctorId && a.AppointmentDate == appointmentDate && a.AppointmentTime == appointmentTime);

            if (exists)
            {
                // Return the same view with error message and required data
                ViewBag.DoctorId = doctorId;
                ViewBag.DoctorName = _context.Doctors.Find(doctorId)?.Name;
                ViewBag.ErrorMessage = "This appointment is already booked. Please select another slot.";

                // Keep the slots available
                ViewBag.AvailableSlots = new List<TimeSpan>
                {
                    new TimeSpan(17, 0, 0),
                    new TimeSpan(17, 30, 0),
                    new TimeSpan(18, 0, 0),
                    new TimeSpan(18, 30, 0),
                    new TimeSpan(19, 0, 0),
                    new TimeSpan(19, 30, 0),
                    new TimeSpan(20, 0, 0)
                };

                return View();
            }

            // Save new appointment
            var appointment = new Appointment
            {
                DoctorId = doctorId,
                PatientName = patientName,
                AppointmentDate = appointmentDate,
                AppointmentTime = appointmentTime
            };

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            return RedirectToAction("ReservationsManagement");
        }
        //ReservationsManagement: action method to display all appointments
        public IActionResult ReservationsManagement()
        {
            var appointments = _context.Appointments
                .Include(a => a.Doctor)
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .ToList();

            return View(appointments);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
