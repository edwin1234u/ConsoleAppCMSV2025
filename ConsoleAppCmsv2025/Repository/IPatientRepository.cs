using ConsoleAppCmsv2025.Model;
using ConsoleAppCmsv2025.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.Repository
{
    public interface IPatientRepository
    {
        Task<int> AddPatientAsync(Patient patient);

        // Login method that returns role ID if authentication is successfull
        Task<int> AuthenticateUserByRoleIdAsync(string username, string password);
        Task<List<Patient>> GetAllPatientAsync();
        Task<List<AppointmentDTO>> GetAllAppointmentsAsync();

        Task<int> AddAppointmentAsync(Appointment appointment);

        Task<List<PatientDTO>> SearchByIdAsync(int patientId);//LINQ1
        Task<List<PatientDTO>> SearchByMobileAsync(string mobileNumber);


        Task<bool> UpdatePatientAsync(Patient patient);
        Task<List<DoctorDTO>> ListAvailableDoctorsAsync();

        Task<List<PatientHistoryDTO>> GetPatientHistoryAsync(int patientId);
        Task<bool> AddPrescribedMedicineAsync(PrescribedMedicineDTO medicine);
        Task<bool> AddPrescribedLabTestAsync(PrescribedLabTestDTO labTest);
        Task<List<LabTestReportDTO>> GetLabTestReportsAsync(int patientId);


        //new

        Task<List<AppointmentDTO>> GetAppointmentsByDoctorIdAsync(int doctorId);


        Task<int> GetDoctorIdByUsernameAsync(string username);

     


    }
}
