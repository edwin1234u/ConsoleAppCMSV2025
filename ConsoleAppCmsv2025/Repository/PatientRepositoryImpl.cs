using ClassLibraryInventoryDatabaseConnection;
using ConsoleAppCmsv2025.Model;
using ConsoleAppCmsv2025.ViewModel;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.Repository
{
    public class PatientRepositoryImpl : IPatientRepository
    {
        private readonly string winConnString = ConfigurationManager.ConnectionStrings["CsWinSql"].ConnectionString;

        public async Task<int> AddPatientAsync(Patient patient)
        {
            int patientId = 0;

            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                SqlCommand cmd = new SqlCommand("sp_RegisterPatient", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@PatientName", patient.PatientName);
                cmd.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth);
                cmd.Parameters.AddWithValue("@Gender", patient.Gender);
                cmd.Parameters.AddWithValue("@MobileNumber", patient.MobileNumber);
                cmd.Parameters.AddWithValue("@Address", patient.Address);
                cmd.Parameters.AddWithValue("@BloodGroup", patient.BloodGroup);
                cmd.Parameters.AddWithValue("@Email", patient.Email);
                cmd.Parameters.AddWithValue("@MembershipId", patient.MembershipId);

                SqlParameter patientIdParam = new SqlParameter("@PatientId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(patientIdParam);

                await cmd.ExecuteNonQueryAsync();

                if (patientIdParam.Value != DBNull.Value)
                    patientId = Convert.ToInt32(patientIdParam.Value);
            }

            return patientId;
        }

        public async Task<int> AuthenticateUserByRoleIdAsync(string username, string password)
        {
            int roleId = 0;

            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                SqlCommand cmd = new SqlCommand("sp_ReturnRoleId", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@UserName", username);
                cmd.Parameters.AddWithValue("@Password", password);

                SqlParameter roleIdParam = new SqlParameter("@RoleId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(roleIdParam);

                await cmd.ExecuteNonQueryAsync();

                if (roleIdParam.Value != DBNull.Value)
                    roleId = Convert.ToInt32(roleIdParam.Value);
            }

            return roleId;
        }

        public async Task<bool> AddPrescribedLabTestAsync(PrescribedLabTestDTO labTest)
        {
            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                SqlCommand cmd = new SqlCommand("sp_AddPrescribedLabTest", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@PatientId", labTest.PatientId);
                cmd.Parameters.AddWithValue("@DoctorId", labTest.DoctorId);
                cmd.Parameters.AddWithValue("@LabTestName", labTest.LabTestName);
                cmd.Parameters.AddWithValue("@Instructions", labTest.Instructions);
                cmd.Parameters.AddWithValue("@PrescribedOn", labTest.PrescribedOn);

                // FIXED: Changed from ExecuteNonQueryAsync to ExecuteScalarAsync
                var result = await cmd.ExecuteScalarAsync();
                return result != null && Convert.ToInt32(result) == 1;
            }
        }

        public async Task<List<Patient>> GetAllPatientAsync()
        {
            var patients = new List<Patient>();
            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllPatients", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        patients.Add(new Patient
                        {
                            PatientId = (int)reader["PatientId"],
                            PatientName = reader["PatientName"].ToString(),
                            DateOfBirth = reader["DateOfBirth"] == DBNull.Value ? null : (DateTime?)reader["DateOfBirth"],
                            Gender = reader["Gender"].ToString(),
                            MobileNumber = reader["MobileNumber"].ToString(),
                            Address = reader["Address"].ToString(),
                            BloodGroup = reader["BloodGroup"].ToString(),
                            Email = reader["Email"].ToString(),
                            MembershipId = reader["MembershipId"] == DBNull.Value ? null : (int?)reader["MembershipId"],
                            IsActive = (bool)reader["IsActive"]
                        });
                    }
                }
            }
            return patients;
        }

        public async Task<List<AppointmentDTO>> GetAllAppointmentsAsync()
        {
            var appointments = new List<AppointmentDTO>();
            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllAppointments", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        appointments.Add(new AppointmentDTO
                        {
                            AppointmentId = (int)reader["AppointmentId"],
                            AppointmentDate = reader["AppointmentDate"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["AppointmentDate"],
                            TokenNumber = reader["TokenNumber"] == DBNull.Value ? 0 : (int)reader["TokenNumber"],
                            ConsultationStatus = reader["ConsultationStatus"].ToString(),
                            PatientName = reader["PatientName"].ToString(),
                            DoctorName = reader["DoctorName"].ToString(),
                            Specialization = reader["Specialization"].ToString(),
                            DoctorId = reader["DoctorId"] == DBNull.Value ? 0 : (int)reader["DoctorId"],
                            IsActive = reader["IsActive"] == DBNull.Value ? true : (bool)reader["IsActive"]
                        });
                    }
                }
            }

            return appointments;
        }

        public async Task<List<PatientDTO>> SearchByIdAsync(int patientId)
        {
            var patients = new List<PatientDTO>();

            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetPatientById", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@PatientId", patientId);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        patients.Add(new PatientDTO
                        {
                            PatientId = (int)reader["PatientId"],
                            PatientName = reader["PatientName"].ToString(),
                            DateOfBirth = reader["DateOfBirth"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["DateOfBirth"],
                            Gender = reader["Gender"].ToString(),
                            MobileNumber = reader["MobileNumber"].ToString(),
                            Address = reader["Address"].ToString(),
                            Email = reader["Email"].ToString(),
                            BloodGroup = reader["BloodGroup"].ToString(),
                            MembershipType = "N/A" // hardcoded since DB doesn't return it
                        });
                    }
                }
            }

            return patients;
        }

        public async Task<List<LabTestReportDTO>> GetLabTestReportsAsync(int patientId)
        {
            var reports = new List<LabTestReportDTO>();
            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetLabTestReports", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@PatientId", patientId);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        reports.Add(new LabTestReportDTO
                        {
                            LabTestReportId = (int)reader["LabTestReportId"],
                            PatientId = (int)reader["PatientId"],
                            LabTestName = reader["LabTestName"].ToString(),
                            Result = reader["Result"].ToString(),
                            ReportDate = reader["ReportDate"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["ReportDate"]
                        });
                    }
                }
            }
            return reports;
        }

        public async Task<List<PatientHistoryDTO>> GetPatientHistoryAsync(int patientId)
        {
            var history = new List<PatientHistoryDTO>();
            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetPatientHistory", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@PatientId", patientId);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        history.Add(new PatientHistoryDTO
                        {
                            HistoryId = (int)reader["HistoryId"],
                            PatientId = (int)reader["PatientId"],
                            DoctorId = (int)reader["DoctorId"],
                            VisitDate = reader["VisitDate"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["VisitDate"],
                            Diagnosis = reader["Diagnosis"].ToString(),
                            Notes = reader["Notes"].ToString()
                        });
                    }
                }
            }
            return history;
        }

        public async Task<List<PatientDTO>> SearchByMobileAsync(string mobileNumber)
        {
            var patients = new List<PatientDTO>();

            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetPatientByMobile", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@MobileNumber", mobileNumber);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        patients.Add(new PatientDTO
                        {
                            PatientId = (int)reader["PatientId"],
                            PatientName = reader["PatientName"].ToString(),
                            DateOfBirth = reader["DateOfBirth"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["DateOfBirth"],
                            Gender = reader["Gender"].ToString(),
                            MobileNumber = reader["MobileNumber"].ToString(),
                            Address = reader["Address"].ToString(),
                            Email = reader["Email"].ToString(),
                            BloodGroup = reader["BloodGroup"].ToString(),
                            MembershipType = reader["MembershipType"].ToString()
                        });
                    }
                }
            }

            return patients;
        }

        public async Task<int> AddAppointmentAsync(Appointment appointment)
        {
            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                SqlCommand cmd = new SqlCommand("sp_AddAppointment", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@PatientId", appointment.PatientId);
                cmd.Parameters.AddWithValue("@DoctorId", appointment.DoctorId);
                cmd.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
                cmd.Parameters.AddWithValue("@TokenNumber", appointment.TokenNumber);
                cmd.Parameters.AddWithValue("@ConsultationStatus", appointment.ConsultationStatus ?? "Scheduled");
                cmd.Parameters.AddWithValue("@UserId", appointment.UserId);
                cmd.Parameters.AddWithValue("@IsActive", appointment.IsActive);

                var result = await cmd.ExecuteScalarAsync();
                return result == null ? 0 : Convert.ToInt32((decimal)result);
            }
        }

        public async Task<List<DoctorDTO>> ListAvailableDoctorsAsync()
        {
            var doctors = new List<DoctorDTO>();

            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllDoctors", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        doctors.Add(new DoctorDTO
                        {
                            DoctorId = (int)reader["DoctorId"],
                            DoctorName = reader["DoctorName"].ToString(),
                            Specialization = reader["Specialization"].ToString()
                        });
                    }
                }
            }

            return doctors;
        }

        public async Task<bool> AddPrescribedMedicineAsync(PrescribedMedicineDTO med)
        {
            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                SqlCommand cmd = new SqlCommand("sp_AddPrescribedMedicine", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@PatientId", med.PatientId);
                cmd.Parameters.AddWithValue("@DoctorId", med.DoctorId);
                cmd.Parameters.AddWithValue("@MedicineName", med.MedicineName);
                cmd.Parameters.AddWithValue("@Dosage", med.Dosage);
                cmd.Parameters.AddWithValue("@Instructions", med.Instructions);
                cmd.Parameters.AddWithValue("@PrescribedOn", med.PrescribedOn);

                // FIXED: Changed from ExecuteNonQueryAsync to ExecuteScalarAsync
                var result = await cmd.ExecuteScalarAsync();
                return result != null && Convert.ToInt32(result) == 1;
            }
        }

        // FIXED: GetAppointmentsByDoctorIdAsync method
        public async Task<List<AppointmentDTO>> GetAppointmentsByDoctorIdAsync(int doctorId)
        {
            var appointments = new List<AppointmentDTO>();

            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                // Using direct SQL query instead of stored procedure
                string query = @"
                    SELECT 
                        a.AppointmentId,
                        a.AppointmentDate,
                        a.TokenNumber,
                        a.ConsultationStatus,
                        p.PatientId,
                        p.PatientName,
                        p.MobileNumber,
                        p.Gender,
                        p.BloodGroup,
                        u.FullName AS DoctorName,
                        s.SpecializationName AS Specialization,
                        m.MembershipType
                    FROM TblAppointment a
                    INNER JOIN TblPatient p ON a.PatientId = p.PatientId
                    INNER JOIN TblDoctor d ON a.DoctorId = d.DoctorId
                    INNER JOIN TblUser u ON d.UserId = u.UserId
                    INNER JOIN TblSpecialization s ON d.SpecializationId = s.SpecializationId
                    LEFT JOIN TblMembership m ON p.MembershipId = m.MembershipId
                    WHERE a.DoctorId = @DoctorId
                    AND a.IsActive = 1
                    AND p.IsActive = 1
                    AND d.IsActive = 1
                    ORDER BY a.AppointmentDate DESC, a.TokenNumber ASC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DoctorId", doctorId);

                    // Ensure connection is open
                    if (conn.State != ConnectionState.Open)
                        await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            appointments.Add(new AppointmentDTO
                            {
                                AppointmentId = reader.GetInt32(reader.GetOrdinal("AppointmentId")),
                                AppointmentDate = reader.GetDateTime(reader.GetOrdinal("AppointmentDate")),
                                TokenNumber = reader.GetInt32(reader.GetOrdinal("TokenNumber")),
                                ConsultationStatus = reader.GetString(reader.GetOrdinal("ConsultationStatus")),
                                PatientId = reader.GetInt32(reader.GetOrdinal("PatientId")),
                                PatientName = reader.GetString(reader.GetOrdinal("PatientName")),
                                DoctorName = reader.GetString(reader.GetOrdinal("DoctorName")),
                                Specialization = reader.GetString(reader.GetOrdinal("Specialization")),
                            });
                        }
                    }
                }
            }

            return appointments;
        }

        public async Task<int> GetDoctorIdByUsernameAsync(string username)
        {
            int doctorId = 0;
            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                string sql = @"
                    SELECT d.DoctorId
                    FROM TblDoctor d
                    JOIN TblUser u ON d.UserId = u.UserId
                    WHERE u.UserName = @username";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);

                    if (conn.State != ConnectionState.Open)
                        await conn.OpenAsync();

                    var result = await cmd.ExecuteScalarAsync();
                    if (result != null)
                        doctorId = Convert.ToInt32(result);
                }
            }
            return doctorId;
        }

        public async Task<bool> UpdatePatientAsync(Patient patient)
        {
            using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdatePatient", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@PatientId", patient.PatientId);
                cmd.Parameters.AddWithValue("@PatientName", patient.PatientName);
                cmd.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth);
                cmd.Parameters.AddWithValue("@Gender", patient.Gender);
                cmd.Parameters.AddWithValue("@MobileNumber", patient.MobileNumber);
                cmd.Parameters.AddWithValue("@Address", patient.Address);
                cmd.Parameters.AddWithValue("@BloodGroup", patient.BloodGroup);
                cmd.Parameters.AddWithValue("@Email", patient.Email);
                cmd.Parameters.AddWithValue("@MembershipId", patient.MembershipId);
                cmd.Parameters.AddWithValue("@IsActive", patient.IsActive);

                int rowsAffected = await cmd.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
        }

       
        }
    }
