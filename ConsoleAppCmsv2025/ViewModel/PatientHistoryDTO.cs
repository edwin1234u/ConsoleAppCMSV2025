using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.ViewModel
{
    public class PatientHistoryDTO
    {
        public int HistoryId { get; set; }       // TblConsultation.ConsultationId
        public int PatientId { get; set; }
        public int DoctorId { get; set; }        // from TblAppointment.DoctorId
        public DateTime VisitDate { get; set; }  // from TblAppointment.AppointmentDate
        public string Diagnosis { get; set; }    // TblConsultation.Diagnosis
        public string Notes { get; set; }        // TblConsultation.Notes
    }
}
