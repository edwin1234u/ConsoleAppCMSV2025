using ConsoleAppCmsv2025.Model;
using ConsoleAppCmsv2025.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.Service
{
    internal interface IPatientService
    {
        Task<int> AuthenticateUserByRoleIdAsync(string username, string password);
        // add user
        Task<int> AddPatientAsync(Patient patient);

        // Edit user
        Task<bool> EditPatientAsync(Patient patient);
        Task<List<AppointmentDTO>> GetAllAppointmentsAsync();
        Task<List<PatientDTO>> SearchByIdAsync(int patientId); //LINQ 1
        Task<List<PatientDTO>> SearchByMobileAsync(string mobileNumber);

        Task<List<DoctorDTO>> ListAvailableDoctorsAsync(); //LINQ 2
        Task<int> AddAppointmentAsync(Appointment appointment);

        // Doctor functionality
        Task<List<PatientHistoryDTO>> GetPatientHistoryAsync(int patientId);
        Task<bool> AddPrescribedMedicineAsync(PrescribedMedicineDTO medicine);
        Task<bool> AddPrescribedLabTestAsync(PrescribedLabTestDTO labTest);
        Task<List<LabTestReportDTO>> GetLabTestReportsAsync(int patientId);
        //new
        Task<List<AppointmentDTO>> GetAppointmentsByDoctorIdAsync(int doctorId);

        Task<int> GetDoctorIdByUsernameAsync(string username);




    }
}
