using System;

namespace SistemaAsistencia.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; } // Relación con estudiante
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
    }
}