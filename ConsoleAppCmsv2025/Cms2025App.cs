using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsoleAppCmsv2025.Model;
using ConsoleAppCmsv2025.Repository;
using ConsoleAppCmsv2025.Service;
using ConsoleAppCmsv2025.Utility;
using ConsoleAppCmsv2025.ViewModel;

namespace ConsoleAppCmsv2025
{
    public class Cms2025App
    {
        static async Task Main(string[] args)
        {
            Console.Title = "Hospital Management System 2025";

            while (true)
            {
                Console.Clear();
                await ShowLoginMenu();
            }
        }

        private static async Task ShowLoginMenu()
        {
            Console.WriteLine("---------------");
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  L O G  I N  ");
            Console.ResetColor();
            Console.WriteLine("---------------");

            string userName = CustomValidation.GetValidatedInput(
                "Enter username: ",
                CustomValidation.ValidateUserName
            );

            string password = CustomValidation.GetValidatedInput(
                "Enter password: ",
                CustomValidation.ValidatePassword,
                true
            );

            // Authenticate user
            IPatientService userService = new PatientServiceImpl(new PatientRepositoryImpl());
            int resultRoleId = await userService.AuthenticateUserByRoleIdAsync(userName, password);

            switch (resultRoleId)
            {
                case 1:
                    CustomValidation.DisplaySuccess("Welcome Admin!");
                    await ShowAdminMenu(userService);
                    break;
                case 2:
                    CustomValidation.DisplaySuccess("Welcome Receptionist!");
                    await ShowReceptionistMenu(userService);
                    break;
                case 3:
                    int doctorId = await userService.GetDoctorIdByUsernameAsync(userName);
                    if (doctorId == 0)
                    {
                        CustomValidation.DisplayError("No doctor linked to this account.");
                        return;
                    }
                    CustomValidation.DisplaySuccess("Welcome Doctor!");
                    await ShowDoctorMenu(userService, doctorId);
                    break;
                default:
                    CustomValidation.DisplayError("Invalid credentials or role. ACCESS DENIED!");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    break;
            }
        }

        private static async Task ShowAdminMenu(IPatientService patientService)
        {
            // Admin menu implementation would go here
            Console.WriteLine("Admin menu is under construction...");
            Console.WriteLine("Press any key to return to login...");
            Console.ReadKey();
        }

        private static async Task ShowDoctorMenu(IPatientService patientService, int doctorId)
        {
            Console.Clear();
            Console.WriteLine("----------");
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Doctor Menu");
            Console.ResetColor();
            Console.WriteLine("----------");

            await HandleDoctorAppointmentsAsync(patientService, doctorId);
        }

        private static async Task HandleDoctorAppointmentsAsync(IPatientService patientService, int doctorId)
        {
            var appointments = await patientService.GetAppointmentsByDoctorIdAsync(doctorId);

            if (appointments == null || !appointments.Any())
            {
                Console.WriteLine("\n-- No appointments found for you today. --");
                Console.WriteLine("Press any key to return to login...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\n-- List of Today's Appointments --");
            foreach (var appt in appointments)
                Console.WriteLine($"{appt.AppointmentId} | {appt.PatientName} | {appt.AppointmentDate:HH:mm} | Dr. {appt.DoctorName}");

            int appointmentId = int.Parse(CustomValidation.GetValidatedInput(
                "\nEnter Appointment Id to select patient: ",
                input => CustomValidation.ValidateNumericInput(input, "Appointment Id", 1)
            ));

            var selectedAppointment = appointments.FirstOrDefault(a => a.AppointmentId == appointmentId);
            if (selectedAppointment == null)
            {
                CustomValidation.DisplayError("Appointment not found.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }

            CustomValidation.DisplaySuccess($"Selected Appointment Id: {appointmentId}");
            await DoctorInteractiveFlowAsync(patientService, selectedAppointment);
        }

        private static async Task DoctorInteractiveFlowAsync(IPatientService patientService, AppointmentDTO appointment)
        {
            int patientId = appointment.PatientId;
            int doctorId = appointment.DoctorId;

            while (true)
            {
                Console.WriteLine("\n--- Patient Management Options ---");
                Console.WriteLine("1. View Patient History");
                Console.WriteLine("2. Prescribe Medicine");
                Console.WriteLine("3. Prescribe Lab Test");
                Console.WriteLine("4. View Lab Test Reports");
                Console.WriteLine("5. Select Another Patient");
                Console.WriteLine("6. Return to Login");
                Console.WriteLine("----------------------------------");

                string choice = CustomValidation.GetValidatedInput(
                    "Enter your choice (1-6): ",
                    input =>
                    {
                        string error = CustomValidation.ValidateNumericInput(input, "Choice", 1, 6);
                        if (error != null) return error;
                        return null;
                    }
                );

                switch (choice)
                {
                    case "1":
                        await ShowPatientHistoryAsync(patientService, patientId);
                        break;
                    case "2":
                        await PrescribeMedicineAsync(patientService, patientId, doctorId);
                        break;
                    case "3":
                        await PrescribeLabTestAsync(patientService, patientId, doctorId);
                        break;
                    case "4":
                        await ShowLabTestReportAsync(patientService, patientId);
                        break;
                    case "5":
                        await HandleDoctorAppointmentsAsync(patientService, doctorId);
                        return;
                    case "6":
                        return;
                }
            }
        }

        private static async Task ShowPatientHistoryAsync(IPatientService patientService, int patientId)
        {
            var history = await patientService.GetPatientHistoryAsync(patientId);
            if (history == null || !history.Any())
            {
                CustomValidation.DisplayWarning("No patient history found.");
                return;
            }

            Console.WriteLine("\n-- Patient History --");
            foreach (var h in history)
                Console.WriteLine($"{h.VisitDate:yyyy-MM-dd} | Dr. {h.DoctorId} | {h.Diagnosis} | {h.Notes}");
        }

        private static async Task PrescribeMedicineAsync(IPatientService patientService, int patientId, int doctorId)
        {
            string medicineName = CustomValidation.GetValidatedInput(
                "Medicine Name: ",
                CustomValidation.ValidateMedicineName
            );

            string dosage = CustomValidation.GetValidatedInput(
                "Dosage: ",
                CustomValidation.ValidateDosage
            );

            string instructions = CustomValidation.GetValidatedInput(
                "Instructions: ",
                CustomValidation.ValidateInstructions
            );

            var med = new PrescribedMedicineDTO
            {
                PatientId = patientId,
                DoctorId = doctorId,
                MedicineName = medicineName,
                Dosage = dosage,
                Instructions = instructions,
                PrescribedOn = DateTime.Now
            };

            bool success = await patientService.AddPrescribedMedicineAsync(med);
            if (success)
                CustomValidation.DisplaySuccess("Medicine prescribed successfully.");
            else
                CustomValidation.DisplayError("Failed to prescribe medicine.");
        }

        private static async Task PrescribeLabTestAsync(IPatientService patientService, int patientId, int doctorId)
        {
            string labTestName = CustomValidation.GetValidatedInput(
                "Lab Test Name: ",
                CustomValidation.ValidateLabTestName
            );

            string instructions = CustomValidation.GetValidatedInput(
                "Instructions: ",
                CustomValidation.ValidateInstructions
            );

            var lab = new PrescribedLabTestDTO
            {
                PatientId = patientId,
                DoctorId = doctorId,
                LabTestName = labTestName,
                Instructions = instructions,
                PrescribedOn = DateTime.Now
            };

            bool success = await patientService.AddPrescribedLabTestAsync(lab);
            if (success)
                CustomValidation.DisplaySuccess("Lab test prescribed successfully.");
            else
                CustomValidation.DisplayError("Failed to prescribe lab test.");
        }

        private static async Task ShowLabTestReportAsync(IPatientService patientService, int patientId)
        {
            var reports = await patientService.GetLabTestReportsAsync(patientId);
            if (reports == null || !reports.Any())
            {
                CustomValidation.DisplayWarning("No lab test reports found.");
                return;
            }

            Console.WriteLine("\n-- Lab Test Reports --");
            foreach (var r in reports)
                Console.WriteLine($"{r.ReportDate:yyyy-MM-dd} | {r.LabTestName} | {r.Result}");
        }

        private static async Task ShowReceptionistMenu(IPatientService patientService)
        {
            Console.Clear();
            while (true)
            {
                Console.WriteLine("----------");
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Receptionist");
                Console.ResetColor();
                Console.WriteLine("----------");

                Console.WriteLine("1. Add Patient");
                Console.WriteLine("2. Search Patient by MMR No");
                Console.WriteLine("3. Search Patient by Mobile No");
                Console.WriteLine("4. Return to Login");
                Console.WriteLine("--------");

                string choice = CustomValidation.GetValidatedInput(
                    "Enter your choice: ",
                    input => CustomValidation.ValidateNumericInput(input, "Choice", 1, 5)
                );

                switch (choice)
                {
                    case "1":
                        await AddPatientAsync(patientService);
                        break;
                    case "2":
                        await HandlePatientSearchAsync(patientService, false);
                        break;
                    case "3":
                        await HandlePatientSearchAsync(patientService, true);
                        break;
                    case "4":
                        return;
                }
            }
        }

        private static async Task HandlePatientSearchAsync(IPatientService patientService, bool searchByMobile)
        {
            PatientDTO foundPatient = null;

            if (searchByMobile)
            {
                string mobile = CustomValidation.GetValidatedInput(
                    "Enter Patient Mobile Number: ",
                    CustomValidation.ValidateMobileNumber
                );

                var patients = await patientService.SearchByMobileAsync(mobile);
                foundPatient = patients?.FirstOrDefault();
            }
            else
            {
                int patientId = int.Parse(CustomValidation.GetValidatedInput(
                    "Enter Patient MMR: ",
                    input => CustomValidation.ValidateNumericInput(input, "Patient MMR", 1)
                ));

                var patients = await patientService.SearchByIdAsync(patientId);
                foundPatient = patients?.FirstOrDefault();
            }

            if (foundPatient == null)
            {
                CustomValidation.DisplayError("Patient not found.");

                string response = CustomValidation.GetValidatedInput(
                    "Do you want to add a new patient? (y/n): ",
                    input =>
                    {
                        if (input.ToLower() != "y" && input.ToLower() != "n")
                            return "Please enter 'y' or 'n'.";
                        return null;
                    }
                );

                if (response.ToLower() == "y")
                {
                    await AddPatientAsync(patientService);
                }
            }
            else
            {
                CustomValidation.DisplaySuccess($"Patient Found: {foundPatient.PatientName}, Mobile: {foundPatient.MobileNumber}");

                string response = CustomValidation.GetValidatedInput(
                    "Do you want to schedule an appointment for this patient? (y/n): ",
                    input =>
                    {
                        if (input.ToLower() != "y" && input.ToLower() != "n")
                            return "Please enter 'y' or 'n'.";
                        return null;
                    }
                );

                if (response.ToLower() == "y")
                {
                    int userId = 1; // This should come from the logged-in user
                    await ShowAppointmentMenuAsync(patientService, foundPatient.PatientId, userId);
                }
            }
        }

        private static async Task ScheduleAppointmentMenuAsync(IPatientService patientService)
        {
            int patientId = int.Parse(CustomValidation.GetValidatedInput(
                "Enter Patient ID to schedule appointment: ",
                input => CustomValidation.ValidateNumericInput(input, "Patient ID", 1)
            ));

            int userId = 1; // This should come from the logged-in user
            await ShowAppointmentMenuAsync(patientService, patientId, userId);
        }

        private static async Task ShowAppointmentMenuAsync(IPatientService patientService, int patientId, int userId)
        {
            while (true)
            {
                Console.WriteLine("---------- Appointment Menu ----------");
                Console.WriteLine("1. List Doctors and Schedule Appointment");
                Console.WriteLine("2. Book appointment for another patient");
                Console.WriteLine("3. Return to Receptionist Menu");
                Console.WriteLine("--------------------------------------");

                string choice = CustomValidation.GetValidatedInput(
                    "Enter your choice: ",
                    input => CustomValidation.ValidateNumericInput(input, "Choice", 1, 3)
                );

                switch (choice)
                {
                    case "1":
                        var doctors = await patientService.ListAvailableDoctorsAsync();
                        if (doctors == null || !doctors.Any())
                        {
                            CustomValidation.DisplayWarning("No doctors available.");
                            break;
                        }

                        foreach (var doc in doctors)
                        {
                            Console.WriteLine($"{doc.DoctorId} - {doc.DoctorName} ({doc.Specialization})");
                        }

                        int doctorId = int.Parse(CustomValidation.GetValidatedInput(
                            "\nEnter Doctor Id from the list: ",
                            input =>
                            {
                                string error = CustomValidation.ValidateNumericInput(input, "Doctor Id", 1);
                                if (error != null) return error;

                                if (!doctors.Any(d => d.DoctorId == int.Parse(input)))
                                    return "Doctor not found in list.";

                                return null;
                            }
                        ));

                        var selectedDoctor = doctors.First(d => d.DoctorId == doctorId);
                        CustomValidation.DisplaySuccess($"Selected Doctor: {selectedDoctor.DoctorName} ({selectedDoctor.Specialization})");

                        string confirm = CustomValidation.GetValidatedInput(
                            "Do you want to schedule an appointment with this doctor? (y/n): ",
                            input =>
                            {
                                if (input.ToLower() != "y" && input.ToLower() != "n")
                                    return "Please enter 'y' or 'n'.";
                                return null;
                            }
                        );

                        if (confirm.ToLower() == "y")
                        {
                            await ScheduleAppointmentAsync(patientService, patientId, doctorId, userId);
                        }
                        break;

                    case "2":
                        patientId = int.Parse(CustomValidation.GetValidatedInput(
                            "Enter another Patient ID to book appointment: ",
                            input => CustomValidation.ValidateNumericInput(input, "Patient ID", 1)
                        ));
                        CustomValidation.DisplaySuccess($"Switched to Patient {patientId}.");
                        break;

                    case "3":
                        return;
                }
            }
        }

        private static List<(int TokenNumber, DateTime Start, DateTime End, string SlotLabel)> GenerateTimeSlots(DateTime date)
        {
            var slots = new List<(int, DateTime, DateTime, string)>();
            int token = 1;
            int slotDurationMinutes = 30;
            DateTime start = date.Date.AddHours(10);
            DateTime end = date.Date.AddHours(22);

            while (start < end && token <= 30)
            {
                var slotEnd = start.AddMinutes(slotDurationMinutes);
                slots.Add((token, start, slotEnd, $"{start:HH:mm} - {slotEnd:HH:mm}"));
                start = slotEnd;
                token++;
            }

            return slots;
        }

        private static async Task<(int TokenNumber, DateTime Start, DateTime End, string SlotLabel)> SelectTokenSlotAsync(
            IPatientService patientService, int doctorId, DateTime appointmentDate)
        {
            var slots = GenerateTimeSlots(appointmentDate.Date);
            var allAppointments = await patientService.GetAllAppointmentsAsync();
            var bookedTokens = allAppointments
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate.Date == appointmentDate.Date)
                .Select(a => a.TokenNumber)
                .ToHashSet();

            var now = DateTime.Now;
            var availableSlots = slots
                .Where(s => !bookedTokens.Contains(s.TokenNumber))
                .ToList();

            Console.WriteLine("\nAvailable Time Slots:");
            foreach (var s in slots)
            {
                bool isBooked = bookedTokens.Contains(s.TokenNumber);
                bool isPast = (appointmentDate.Date == now.Date && s.Start < now);

                if (isBooked || isPast)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{s.TokenNumber} - {s.SlotLabel} {(isBooked ? "(Booked)" : "(Past)")}");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{s.TokenNumber} - {s.SlotLabel}");
                }
            }
            Console.ResetColor();

            int selectedToken = int.Parse(CustomValidation.GetValidatedInput(
                "Select a Token Number from the list: ",
                input =>
                {
                    string error = CustomValidation.ValidateNumericInput(input, "Token Number", 1, 30);
                    if (error != null) return error;

                    int token = int.Parse(input);
                    var chosen = availableSlots.FirstOrDefault(s => s.TokenNumber == token);

                    if (chosen.TokenNumber == 0)
                        return "This token is not available.";

                    if (appointmentDate.Date == now.Date && chosen.Start < now)
                        return "This time slot has already passed.";

                    return null;
                }
            ));

            return availableSlots.First(s => s.TokenNumber == selectedToken);
        }

        private static async Task ScheduleAppointmentAsync(IPatientService patientService, int patientId, int doctorId, int userId)
        {
            Console.WriteLine("\nSelect Appointment Date:");
            Console.WriteLine($"1. Today ({DateTime.Today:yyyy-MM-dd})");
            Console.WriteLine($"2. Tomorrow ({DateTime.Today.AddDays(1):yyyy-MM-dd})");

            int dateChoice = int.Parse(CustomValidation.GetValidatedInput(
                "Enter your choice (1-2): ",
                input => CustomValidation.ValidateNumericInput(input, "Choice", 1, 2)
            ));

            DateTime appointmentDate = (dateChoice == 1) ? DateTime.Today : DateTime.Today.AddDays(1);

            var selected = await SelectTokenSlotAsync(patientService, doctorId, appointmentDate);

            // keep looping until a valid slot is found
            while (selected.Start < DateTime.Now || selected.TokenNumber == 0)
            {
                Console.WriteLine($"No available slots on {appointmentDate:yyyy-MM-dd}, checking next day...");
                appointmentDate = appointmentDate.AddDays(1);
                selected = await SelectTokenSlotAsync(patientService, doctorId, appointmentDate);
            }

            var appointment = new Appointment
            {
                PatientId = patientId,
                DoctorId = doctorId,
                AppointmentDate = selected.Start,
                TokenNumber = selected.TokenNumber,
                ConsultationStatus = "Scheduled",
                UserId = userId,
                IsActive = true
            };

            int result = await patientService.AddAppointmentAsync(appointment);
            if (result > 0)
            {
                CustomValidation.DisplaySuccess(
                    $"Appointment scheduled for Patient {patientId} with Doctor {doctorId} on {selected.Start:yyyy-MM-dd HH:mm} (Token {selected.TokenNumber})"
                );
            }
            else
            {
                CustomValidation.DisplayError("Failed to schedule appointment.");
            }
        }


        private static async Task AddPatientAsync(IPatientService patientService)
        {
            Console.WriteLine("\n--- Add New Patient ---");

            string patientName = CustomValidation.GetValidatedInput(
                "Enter Patient Name: ",
                CustomValidation.ValidatePatientName
            );

            DateTime dob;
            while (true)
            {
                string dobInput = CustomValidation.GetValidatedInput(
                    "Enter DOB (yyyy-MM-dd): ",
                    input =>
                    {
                        if (!CustomValidation.IsValidDate(input, out _))
                            return "Invalid date format. Please use yyyy-MM-dd.";
                        return null;
                    }
                );

                CustomValidation.IsValidDate(dobInput, out dob);
                string error = CustomValidation.ValidateDateOfBirth(dob);
                if (error == null) break;
                CustomValidation.DisplayError(error);
            }

            string gender = CustomValidation.GetValidatedInput(
                "Select Gender (Male/Female/Other): ",
                CustomValidation.ValidateGender
            );

            string mobileNumber = CustomValidation.GetValidatedInput(
                "Enter Mobile Number: ",
                CustomValidation.ValidateMobileNumber
            );

            string address = CustomValidation.GetValidatedInput(
                "Enter Address: ",
                CustomValidation.ValidateAddress
            );

            // Blood group selection
            string[] bloodGroups = { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            Console.WriteLine("Select Blood Group:");
            for (int i = 0; i < bloodGroups.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {bloodGroups[i]}");
            }

            int bgChoice = int.Parse(CustomValidation.GetValidatedInput(
                "Enter choice (1-8): ",
                input => CustomValidation.ValidateNumericInput(input, "Blood Group choice", 1, 8)
            ));

            string bloodGroup = bloodGroups[bgChoice - 1];

            string email = CustomValidation.GetValidatedInput(
                "Enter Email: ",
                CustomValidation.ValidateEmail
            );

            string isActiveInput = CustomValidation.GetValidatedInput(
                "Is Active (y/n): ",
                input =>
                {
                    if (input.ToLower() != "y" && input.ToLower() != "n")
                        return "Please enter 'y' or 'n'.";
                    return null;
                }
            );

            bool isActive = isActiveInput.ToLower() == "y";

            Patient newPatient = new Patient
            {
                PatientName = patientName,
                DateOfBirth = dob,
                Gender = gender,
                MobileNumber = mobileNumber,
                Address = address,
                BloodGroup = bloodGroup,
                Email = email,
                IsActive = isActive
            };

            int newlyGeneratedPatientId = await patientService.AddPatientAsync(newPatient);
            if (newlyGeneratedPatientId > 0)
            {
                CustomValidation.DisplaySuccess($"Patient added successfully: PatientId: {newlyGeneratedPatientId}");
            }
            else
            {
                CustomValidation.DisplayError("Failed to add patient.");
            }
        }
    }
}