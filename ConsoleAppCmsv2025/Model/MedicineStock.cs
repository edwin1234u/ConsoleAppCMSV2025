using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.Model
{
    public class MedicineStock
    {
        public int MedicineStockId { get; set; }
        public int MedicineId { get; set; }
        public int StockInHand { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }

        public Medicine Medicine { get; set; }
    }
}
