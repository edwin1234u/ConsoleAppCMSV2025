using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.ViewModel
{
    public class PatientDTO
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public DateTime? DateOfBirth { get; set; } // Nullable if allowed
        public string Gender { get; set; }
        public string MobileNumber { get; set; }
        public string Address { get; set; }
        public string BloodGroup { get; set; }
        public string Email { get; set; }
        public int? MembershipId { get; set; } 
        public bool IsActive { get; set; }      
        public string MembershipType { get; set; } 
    }
}
