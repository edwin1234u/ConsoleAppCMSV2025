using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.Model
{
    public class LabTestCategory
    {
        public int LabTestCategoryId { get; set; }
        public string LabTestCategoryName { get; set; }
        public bool IsActive { get; set; }

        public ICollection<LabTest> LabTests { get; set; }
    }
}
