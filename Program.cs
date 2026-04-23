namespace Healthcare_Management_System_OOP_version
{
    internal class Program
    {

        static List<Patient> patients = new List<Patient>(); // List to store patient records

        public static void SeedData()
        {
            patients.Add( new Patient("Ali Hassan", "Flu", "General", "A+") );
            patients.Add( new Patient("Sara Ahmed", "Fracture", "Orthopedics", "O-") );
            patients.Add( new Patient("Omar Khalid", "Diabetes", "Cardiology", "B+") );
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

        // function to register a new patient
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

            patients.Add ( new Patient(name, diagnose, department, bloodType) ) ;
        }

        // function to find a patient 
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

        // function to admit a patient
        public static void AdmitPatient()
        {
            Console.WriteLine("Enter patient name or ID to admit: ");
            string input = Console.ReadLine();
            Patient patient = FindPatient(input);

            if (patient != null)
            {
                Console.WriteLine("Enter the doctor's name to admit under: ");
                string doctorName = Console.ReadLine();

                patient.Admit(doctorName);
            }

            else
            Console.WriteLine("patient not found");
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

                        // DischargePatient();

                        break;

                    case 4:

                        // SearchPatient();

                        break;

                    case 5:

                        // ListAdmittedPatients();

                        break;

                    case 6:

                        // TransferPatient();

                        break;

                    case 7:

                        // ViewMostVisitedPatients();

                        break;

                    case 8:

                        // SearchPatientsByDepartment();

                        break;

                    case 9:

                        // BillingReport();

                        break;

                    case 10:

                        // AddDoctor();

                        break;

                    case 11:

                        // DoctorSalaryReport();

                        break;

                    case 12:

                        exit = true;
                        Console.WriteLine("Exiting the system. Goodbye!");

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

        public static int patientCount = 0;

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

    }







    }
