using ConsoleAppCmsv2025.Model;
using ConsoleAppCmsv2025.Repository;
using ConsoleAppCmsv2025.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.Service
{
    public class PatientServiceImpl : IPatientService
    {
        private readonly IPatientRepository _userRepository;
        public PatientServiceImpl(IPatientRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<int> AddAppointmentAsync(Appointment appointment)
        {
            return await _userRepository.AddAppointmentAsync(appointment);
        }

        public async Task<int> AddPatientAsync(Patient patient)
        {
            return await _userRepository.AddPatientAsync(patient);
        }
        public async Task<List<AppointmentDTO>> GetAllAppointmentsAsync()
        {
            return await _userRepository.GetAllAppointmentsAsync();
        }


        //public Task<int> AddPatientAsync(User newUserInfo)
        //{
        //    throw new NotImplementedException();
        //}

        public async Task<int> AuthenticateUserByRoleIdAsync(string username, string password)
        {
            // checking validations for business rules
            return await _userRepository.AuthenticateUserByRoleIdAsync(username, password);
        }

        public async Task<bool> EditPatientAsync(Patient patient)
        {
            return await _userRepository.UpdatePatientAsync(patient);
        }

        public async Task<List<DoctorDTO>> ListAvailableDoctorsAsync()
        {
            return await _userRepository.ListAvailableDoctorsAsync();
        }

        public async Task<List<PatientDTO>> SearchByMobileAsync(string mobileNumber)
        {
            return await _userRepository.SearchByMobileAsync(mobileNumber);
        }


        public async Task<List<PatientDTO>> SearchByIdAsync(int patientId)
        {
            return await _userRepository.SearchByIdAsync(patientId);
        }
        public async Task<bool> AddPrescribedMedicineAsync(PrescribedMedicineDTO medicine)
        {
            return await _userRepository.AddPrescribedMedicineAsync(medicine);
        }

        public async Task<bool> AddPrescribedLabTestAsync(PrescribedLabTestDTO labTest)
        {
            return await _userRepository.AddPrescribedLabTestAsync(labTest);
        }

        public async Task<List<LabTestReportDTO>> GetLabTestReportsAsync(int patientId)
        {
            return await _userRepository.GetLabTestReportsAsync(patientId);
        }

        public async Task<List<PatientHistoryDTO>> GetPatientHistoryAsync(int patientId)
        {
            return await _userRepository.GetPatientHistoryAsync(patientId);
        }
        //new

        public async Task<List<AppointmentDTO>> GetAppointmentsByDoctorIdAsync(int doctorId)
        {
            return await _userRepository.GetAppointmentsByDoctorIdAsync(doctorId);
        }

        public async Task<int> GetDoctorIdByUsernameAsync(string username)
        {
            return await _userRepository.GetDoctorIdByUsernameAsync(username);
        }



    }
}
