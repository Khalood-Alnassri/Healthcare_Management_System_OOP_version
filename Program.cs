using System;
using System.Xml.Linq;

namespace Healthcare_Management_System_OOP_version
{
    internal class Program
    {

        static List<Patient> patients = new List<Patient>(); // List to store patient records
        static List<Doctor> doctors = new List<Doctor>(); // List to store doctor records

        public static void SeedData()
        {
            patients.Add(new Patient("Ali Hassan", "Flu", "General", "A+"));
            patients.Add(new Patient("Sara Ahmed", "Fracture", "Orthopedics", "O-"));
            patients.Add(new Patient("Omar Khalid", "Diabetes", "Cardiology", "B+"));

            doctors.Add(new Doctor("Noor", 5));
            doctors.Add(new Doctor("Salem", 3));
            doctors.Add(new Doctor("Hana", 8));
        }
        public static void DisplayMenu()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("===== Healthcare Management System =====");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("1. Register New Patient.");
            Console.WriteLine("2. Admit Patient.");
            Console.WriteLine("3. Discharge Patient.");
            Console.WriteLine("4. Search Patient.");
            Console.WriteLine("5. List All dmitted Patients.");
            Console.WriteLine("6. Transfer Patient to Another Doctor.");
            Console.WriteLine("7. View Most Visited Patients.");
            Console.WriteLine("8. Search Patients by Department.");
            Console.WriteLine("9. Billing Report.");
            Console.WriteLine("10. Add Doctor");
            Console.WriteLine("11. Doctor Salary Report");
            Console.WriteLine("12. Exit.");
            Console.WriteLine("==========================================");
        }

        static public int SelectMenuChoice()
        {
            int option;

            while (true)
            {
                Console.Write("Choose option: ");
                string input = Console.ReadLine() ?? string.Empty;

                if (int.TryParse(input, out option))
                {
                    if (option >= 1 && option <= 12)
                    {
                        return option;
                    }
                    else
                    {
                        Console.WriteLine("Please choose a number between 1 and 12.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }

        }

        // case 1: function to register a new patient
        public static void RegisterPatient()
        {
            Console.WriteLine("Enter patient name: ");
            string name = Console.ReadLine().ToLower();

            Console.WriteLine("Enter the diagnose: ");
            string diagnose = Console.ReadLine().ToLower();

            Console.WriteLine("Enter the department: ");
            string department = Console.ReadLine().ToLower();

            Console.WriteLine("Enter the blood type: ");
            string bloodType = Console.ReadLine().ToUpper();

            patients.Add(new Patient(name, diagnose, department, bloodType));
        }

        // helper function to find a patient 
        public static Patient FindPatient(string Input)
        {
            for (int i = 0; i < patients.Count(); i++)
            {
                if (patients[i].Name.ToLower() == Input.ToLower() || patients[i].patientID.ToLower() == Input.ToLower())
                {
                    return patients[i];
                }
            }
            return null; // Return null if no matching patient is found
        }

        // helper function to find a doctor
        public static Doctor FindDoctor(string Input)
        {
            for (int i = 0; i < doctors.Count(); i++)
            {
                if (doctors[i].Name.ToLower() == Input.ToLower())
                {
                    return doctors[i];
                }
            }
            return null; // Return null if no matching doctor is found
        }
        // case 2: function to admit a patient
        public static void AdmitPatient()
        {
            Console.WriteLine("Enter patient name or ID to admit: ");
            string input = Console.ReadLine();
            Patient patient = FindPatient(input);

            if (patient != null)
            {
                Console.WriteLine("Enter the doctor's name to admit under: ");
                string doctorName = Console.ReadLine();
                Doctor doctor = FindDoctor(doctorName);

                if (doctor != null)
                {
                    if (doctor.availableSlots > 0)
                    {
                        doctor.availableSlots--;
                        Doctor.visitCount++;

                        patient.Admit(doctorName);
                    }
                    else
                    {
                        Console.WriteLine($"Dr. {doctor.Name} has no available slots for new patients.");
                    }
                }

                else
                {
                    Console.WriteLine("Doctor not found. Please add the doctor to the system before admitting the patient.");
                }
            }
            else
                Console.WriteLine("patient not found");
        }

        // case 3: function to discharge a patient
        public static void DischargePatient()
        {
            Console.WriteLine("Enter patient name or ID to discharge: ");
            string input = Console.ReadLine();
            Patient patient = FindPatient(input);
            if (patient != null)
            {
                patient.Discharge();

                Doctor doctor = FindDoctor(patient.assignedDoctor);
               
                if (doctor != null)
                {
                    // update doctor available slots and visit count when patient is discharged
                    doctor.availableSlots ++;
                    int AvailableSlots = doctor.availableSlots;
                    string doctorDisplay = doctor.Name.Replace("Dr ", "Dr. ");
                   Console.WriteLine(doctorDisplay + " now has: " + AvailableSlots + " slot(s) available.");
                }

                else
                {
                    Console.WriteLine("Warning: assigned doctor not found in registry.Slots not updated.");
                }

            }
            else
                Console.WriteLine("patient not found");
        }

        // case 4: function to search for a patient and display their information
        public static void SearchPatient()
        {
            Console.WriteLine("Enter patient name or ID to search: ");
            string input = Console.ReadLine();
            Patient patient = FindPatient(input);
            if (patient != null)
            {
                patient.PatientInformation();
            }
            else
                Console.WriteLine("patient not found");
        }

        // case 5: function to list all admitted patients
        public static void ListAdmittedPatients()
        {
            Console.WriteLine("List of Admitted Patients:");
            foreach (Patient patient in patients)
            {
                if (patient.admitted)
                {
                    Console.WriteLine("===================================================");
                    patient.PatientInformation();
                }
            }
            if (!patients.Any(p => p.admitted))
            {
                Console.WriteLine("No patients are currently admitted.");
            }
        }

        // case 6: function to transfer a patient to another doctor
        public static void TransferPatient()
        {
            Console.WriteLine("Enter patient name or ID to transfer: ");
            string input = Console.ReadLine();
            Patient patient = FindPatient(input);
            if (patient != null)
            {
                Console.WriteLine("Enter the new doctor's name to transfer to: ");
                string newDoctorName = Console.ReadLine();
                patient.Transfer(newDoctorName);
            }
            else
                Console.WriteLine("patient not found");
        }

        // cases 7: function to view the most visited patients 
        public static void ViewMostVisitedPatients()
        {
            for (int visit = 100; visit >= 0; visit--) // to loop through visit counts from highest to lowest
            {
                foreach (Patient patient in patients) // to loop through all patients and display those with the current visit count 
                {
                    if (patient.visitCount == visit)
                    {
                        Console.WriteLine("==================================================");
                        patient.PatientInformation();
                    }
                }
            }
        }

        // case 8: function to search patients by department
        public static void SearchPatientsByDepartment()
        {
            Console.WriteLine("Enter department to search for patients: "); // to get the department name from the user
            string department = Console.ReadLine().ToLower();

            Console.WriteLine($"Patients in {department} department:");

            foreach (Patient patient in patients) // to loop through all patients and display those in the specified department
            {
                patient.SearchPatientsByDepartment(department);
            }
        }

        // helper function to select a choice between two options
        static public int SelectChoice()
        {
            int option;

            while (true)
            {
                Console.WriteLine("Enter your choice: ");
                string choice = Console.ReadLine() ?? string.Empty;

                if (int.TryParse(choice, out option))
                {

                    if (option == 1 || option == 2)
                    {
                        return option;
                    }

                    else
                    {
                        Console.WriteLine("Invalid choice. Please enter 1 or 2.");
                    }
                }
            }
        }
        // case 9: function to generate a billing report for all patients
        public static void BillingReport()
        {
            Console.WriteLine("===== Sub Menu =====");
            Console.WriteLine("1. System billing amount.");
            Console.WriteLine("2. Individual patient billing.");

            int choice = SelectChoice();
            if (choice == 1)
            {
                double TotalAmount = 0;
                double maxIndividualBilling = 0;
                double minIndividualBilling = double.MaxValue;

                for (int i = 0; i < patients.Count; i++)
                {

                    TotalAmount += patients[i].billingAmount;

                    if (patients[i].billingAmount > 0)
                    {
                        maxIndividualBilling = Math.Max(maxIndividualBilling, patients[i].billingAmount);
                        minIndividualBilling = Math.Min(minIndividualBilling, patients[i].billingAmount);
                    }
                }

                Console.WriteLine("Total amount = " + Math.Round(TotalAmount, 2) + " OMR");

                if (minIndividualBilling != double.MaxValue)
                {
                    Console.WriteLine("Highest individual billing: " + Math.Round(maxIndividualBilling, 2) + "OMR");
                    Console.WriteLine("Lowest individual billing: " + Math.Round(minIndividualBilling, 2) + "OMR");
                }
            }

            else if (choice == 2)
            {
                Console.WriteLine("Enter patient ID or patient name: ");
                string input = Console.ReadLine() ?? string.Empty;
                Patient patient = FindPatient(input);
                if (patient != null)
                {
                    patient.PatientBillingAmount(input);
                }

                else
                    Console.WriteLine("Patient not found.");
            }
        }

        // case 10: function to add a doctor to the system
        public static void AddDoctor()
        {
            Console.WriteLine("Enter doctor full name: ");
            string docName = (Console.ReadLine() ?? string.Empty).Trim();

            // check if doctor already exists in the system 
            for(int i = 0; i < doctors.Count; i++)
            {
                if (docName == doctors[i].Name)
                {
                    Console.WriteLine("Doctor already exists in the system.");
                    return;
                }

            }

            // format doctor name to have first letter capitalized and the rest in lowercase for consistency
            docName = char.ToUpper(docName[0]) + docName.Substring(1).ToLower();

            Console.WriteLine("Enter available slots for this doctor: ");
            int slots;

            while (!int.TryParse(Console.ReadLine(), out slots) || slots < 1 || slots > 50)
            {
                Console.WriteLine("Invalid input. Enter slots between 1 and 50: ");
            }

            doctors.Add( new Doctor(docName, slots) );
        }

        // case 11: function to generate a doctor salary report
        public static void DoctorSalaryReport()
        {
            Console.WriteLine("===== Doctor Salary Report =====");
            Console.WriteLine("================================");

            string DoctorName = "";
            double maxSalary = 0;
            foreach (Doctor doctor in doctors)
            {
                doctor.DoctorSalaryReport();

                double newMax = Math.Max(maxSalary, doctor.salary);

                if (newMax > maxSalary)
                {
                    maxSalary = newMax;
                    DoctorName = doctor.Name;
                }
            }

            Console.WriteLine("=============================================================");
            Console.WriteLine("Highest earning doctor: " + DoctorName + "-" + maxSalary + " OMR");

        }
        // case 12: to exit the system
        static public bool ExitProgram()
        {
            Console.WriteLine("Are you sure you want to exit? (yes/no): ");
            string confirmExit = Console.ReadLine() ?? string.Empty;

            if (confirmExit == "yes")
            {
                Console.WriteLine("Exiting system...");
                Console.WriteLine("Thank you for using the Healthcare Management System!");
                return true;
            }

            else
            {
                Console.WriteLine("Returning to menu...");
                return false;
            }
        }
        static void Main(string[] args)
        {
            SeedData(); // Seed initial patient data

            bool exit = false;
            while (!exit)
            {
                DisplayMenu();

                int choice = SelectMenuChoice();

                switch (choice)
                {
                    case 1:

                        RegisterPatient();

                        break;

                    case 2:

                        AdmitPatient();

                        break;

                    case 3:

                        DischargePatient();

                        break;

                    case 4:

                        SearchPatient();

                        break;

                    case 5:

                        ListAdmittedPatients();

                        break;

                    case 6:

                        TransferPatient();

                        break;

                    case 7:

                        ViewMostVisitedPatients();

                        break;

                    case 8:

                        SearchPatientsByDepartment();

                        break;

                    case 9:

                        BillingReport();

                        break;

                    case 10:

                        AddDoctor();

                        break;

                    case 11:

                        DoctorSalaryReport();

                        break;

                    case 12:

                        exit = ExitProgram();

                        break;

                    default:

                        Console.WriteLine("Invalid option. Please try again.");

                        break;
                }

                Console.WriteLine("Press any key to continue....");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    class Patient
    {
        public string Name;
        public string patientID;
        public string diagnose;
        public string department;
        public string bloodType;
        public bool admitted;
        public string assignedDoctor;
        public int visitCount;
        public double billingAmount;
        public DateTime lastVisitDate;
        public DateTime lastDischargeDate;
        public int daysInHospital;

        public static int patientCount = 0; // Static variable to keep track of the number of patients and generate unique IDs

        public Patient() // Default constructor
        {

        }

        // Parameterized constructor to initialize patient details
        public Patient(string name, string diagnose, string department, string bloodType)
        {
            Name = name;
            this.diagnose = diagnose;
            this.department = department;
            this.bloodType = bloodType;

            admitted = false;
            assignedDoctor = "Not Assigned";
            visitCount = 0;
            billingAmount = 0.0;
            lastVisitDate = DateTime.MinValue;
            lastDischargeDate = DateTime.MinValue;
            daysInHospital = 0;

            patientID = "P" + patientCount; // Generate a unique patient ID based on current time ticks

            patientCount++;

            Console.WriteLine($"New patient registered successfully, with ID: {patientID}");
        }

        // Method to admit the patient under a specific doctor
        public void Admit(string doctorName)
        {
            if (!admitted)
            {
                admitted = true;
                assignedDoctor = doctorName;

                visitCount++;
                lastVisitDate = DateTime.Now;

                Console.WriteLine($"Patient {Name} has been admitted under Dr. {assignedDoctor}.");
            }
            else
            {
                Console.WriteLine($"Patient {Name} is already admitted.");
            }
        }

        // Method to discharge the patient 
        public void Discharge()
        {
            if (admitted)
            {
                admitted = false;
                assignedDoctor = "Not Assigned";
                lastDischargeDate = DateTime.Now;
                daysInHospital = (lastDischargeDate - lastVisitDate).Days;
                Console.WriteLine($"Patient {Name} has been discharged after {daysInHospital} days in the hospital.");
            }
            else
            {
                Console.WriteLine($"Patient {Name} is not currently admitted.");
            }
        }

        // Method to display patient information
        public void PatientInformation()
        {
            Console.WriteLine($"Patient ID: {patientID}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Diagnose: {diagnose}");
            Console.WriteLine($"Department: {department}");
            Console.WriteLine($"Blood Type: {bloodType}");
            Console.WriteLine($"Admitted: {(admitted ? "Yes" : "No")}");
            Console.WriteLine($"Assigned Doctor: {assignedDoctor}");
            Console.WriteLine($"Visit Count: {visitCount}");
            Console.WriteLine($"Billing Amount: ${billingAmount}");
            Console.WriteLine($"Last Visit Date: {(lastVisitDate == DateTime.MinValue ? "N/A" : lastVisitDate.ToString("yyyy-MM-dd"))}");
            Console.WriteLine($"Last Discharge Date: {(lastDischargeDate == DateTime.MinValue ? "N/A" : lastDischargeDate.ToString("yyyy-MM-dd"))}");
            Console.WriteLine($"Days in Hospital: {daysInHospital}");
        }

        // Method to transfer the patient to another doctor
        public void Transfer(string newDoctorName)
        {
            if (admitted)
            {
                assignedDoctor = newDoctorName;
                Console.WriteLine($"Patient {Name} has been transferred to Dr. {assignedDoctor}.");
            }
            else
            {
                Console.WriteLine($"Patient {Name} is not currently admitted and cannot be transferred.");
            }
        }

        // method to search for patients by department 
        public void SearchPatientsByDepartment(string department)
        {
            if (this.department.ToLower() == department.ToLower())
            {
                string diagnosisDisplay;
                if (diagnose.Length > 20)
                {
                    diagnosisDisplay = diagnose.Substring(0, 15) + "...";
                }
                else
                {
                    diagnosisDisplay = diagnose;
                }

                string AdmissionStatus = admitted ? "Admitted" : "Not Admitted";
                Console.WriteLine("============================================================");
                Console.WriteLine("Patient name: " + Name + ",\nPatient ID: " + patientID + ",\nDiagnosis: " + diagnosisDisplay + ",\nStatus: " + AdmissionStatus + ",\nBlood type: " + bloodType);
            }
        }

        // method to calculate Individual patient billing
        public void PatientBillingAmount(string name)
        {
            if (this.Name.ToLower() == name.ToLower() || this.patientID.ToLower() == name.ToLower())
            {

                Console.WriteLine("Patient name: " + Name + ",\nPatient ID: " + patientID + ",\nTotal billing amount: " + Math.Round(billingAmount, 2) + " OMR");

                Random rand = new Random(); // to generate random invoice number for demonstration purposes
                int randomDiscount = rand.Next(5, 21); // Generate a random invoice number between 5 and 20

                double discountAmount = billingAmount * (randomDiscount / 100); // Calculate the discount amount based on the random percentage

                double finalAmount = billingAmount - discountAmount; // Calculate the final amount after applying the discount
                finalAmount = Math.Round(finalAmount, 2); // Round the final amount to 2 decimal places

                Console.WriteLine("Discount applied: " + randomDiscount + "% - Amount after discount: " + finalAmount + " OMR"); // Display the random invoice number
            }

            else

            {
                Console.WriteLine("Patient not found.");
            }

        }


    }

    class Doctor
    {
        public string Name;
        public int availableSlots;
        public static int visitCount = 0;
        public double salary;
        public Doctor() // Default constructor
        {

        }

        // Parameterized constructor to initialize doctor details
        public Doctor(string name, int slot)
        {
            Name = name;
            availableSlots = slot;
            Console.WriteLine("Doctor: " + name + ", added successfully with available slots : " + slot + ".");
        }

        // Method to display doctor salary report
        public void DoctorSalaryReport()
        {
            double BASE_SALARY = 300; // base salary for all doctors
            double BONUS_PER_VISIT = 15; // bonus amount added to salary for each patient assigned

            double salary = Math.Round(BASE_SALARY + (visitCount * BONUS_PER_VISIT), 2);

          
            Console.WriteLine("Dr.: " + Name + "| Total Patients Assigned: " + visitCount + "| Salary: " + salary.ToString() + "OMR");
        }
    }
}
