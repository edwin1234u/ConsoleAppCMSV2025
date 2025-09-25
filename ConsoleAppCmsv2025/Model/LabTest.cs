using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.Model
{
    public class LabTest
    {
        public int LabTestId { get; set; }
        public string TestName { get; set; }
        public int LabTestCategoryId { get; set; }
        public bool IsActive { get; set; }

        public LabTestCategory LabTestCategory { get; set; }
        public ICollection<LabPrescription> LabPrescriptions { get; set; }
    }
}
