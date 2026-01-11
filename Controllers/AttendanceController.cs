using Microsoft.AspNetCore.Mvc;
using SistemaAsistencia.Models; // Usamos el namespace de tu proyecto
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaAsistencia.Controllers
{
    public class AttendanceController : Controller
    {
        // === Simulacion de base de datos (Memoria RAM)
        // Nota: Al reiniciar el proyecto, estos datos se borran.
        private static List<Student> _studentsDb = new List<Student>();
        private static List<Attendance> _attendanceDb = new List<Attendance>();

        public IActionResult Index()
        {
            return View();
        }

        
        // 1. Registro de estudiantes
        
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SaveStudent([FromBody] Student student)
        {
            if (student == null || string.IsNullOrEmpty(student.FullName))
                return BadRequest("Datos inválidos");

            // Se simula ID autoincremental
            student.Id = _studentsDb.Count + 1;
            _studentsDb.Add(student);

            return Ok(new { message = "Estudiante guardado correctamente" });
        }

        
        // 2. Toma de asistencia
        
        public IActionResult TakeAttendance()
        {
            return View();
        }

        // Devuelve todos los rostros para que el JS los compare
        [HttpGet]
        public IActionResult GetAllFaces()
        {
            var faces = _studentsDb.Select(s => new { s.Id, s.FullName, s.FaceDescriptor }).ToList();
            return Ok(faces);
        }

        // Marca la asistencia si el rostro coincide
        [HttpPost]
        public IActionResult MarkAttendance([FromBody] int studentId)
        {
            var today = DateTime.Today;

            // Evitar duplicados el mismo día
            bool alreadyMarked = _attendanceDb.Any(a => a.StudentId == studentId && a.Date.Date == today);
            if (alreadyMarked)
            {
                
                return Ok(new { success = true, message = "Ya habías registrado tu asistencia hoy." });
            }

            var student = _studentsDb.FirstOrDefault(s => s.Id == studentId);
            if (student != null)
            {
                _attendanceDb.Add(new Attendance
                {
                    Id = _attendanceDb.Count + 1,
                    StudentId = studentId,
                    Student = student,
                    Date = DateTime.Now,
                    IsPresent = true
                });
                return Ok(new { success = true, message = $"¡Bienvenido {student.FullName}! Asistencia registrada." });
            }
            return BadRequest("Estudiante no encontrado");
        }

        
        // 3. Reporte
        
        public IActionResult Report()
        {
            var today = DateTime.Today;

            
            var report = _studentsDb.Select(s => new AttendanceViewModel
            {
                StudentName = s.FullName,
                Time = _attendanceDb.FirstOrDefault(a => a.StudentId == s.Id && a.Date.Date == today)?.Date.ToShortTimeString() ?? "--",
                Status = _attendanceDb.Any(a => a.StudentId == s.Id && a.Date.Date == today) ? "PRESENTE" : "AUSENTE"
            }).ToList();

            return View(report);
        }
    }

    // ViewModel auxiliar para la vista de reporte
    public class AttendanceViewModel
    {
        public string StudentName { get; set; }
        public string Time { get; set; }
        public string Status { get; set; }
    }
}