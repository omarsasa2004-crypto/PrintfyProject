using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public int User_Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string National_Id { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateOnly Hire_Date { get; set; }
        public decimal Salary { get; set; }
        public bool Is_Active { get; set; }
        public DateTime  Created_At { get; set; }
        public User User { get; set; }  
        public ICollection<Attendance> Attendances { get; set; }
    }
}
