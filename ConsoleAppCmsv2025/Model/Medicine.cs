using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.Model
{
    public class Medicine
    {
        public int MedicineId { get; set; }
        public string MedicineName { get; set; }
        public bool IsActive { get; set; }

        public ICollection<MedPrescription> MedPrescriptions { get; set; }
        public ICollection<MedicineStock> MedicineStocks { get; set; }
    }
}
