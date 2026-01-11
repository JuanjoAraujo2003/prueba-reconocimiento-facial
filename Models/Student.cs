using System.ComponentModel.DataAnnotations;

namespace SistemaAsistencia.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        
        public string FaceDescriptor { get; set; }
    }
}