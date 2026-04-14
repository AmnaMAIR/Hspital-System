using HospitalSystem.Data;
using HospitalSystem.Models;

var patientRepo = new PatientRepository();
var doctorRepo = new DoctorRepository();

void ClearConsole()
{
    try { Console.Clear(); } catch { Console.WriteLine(); }
}

while (true)
{
    ClearConsole();
    Console.WriteLine("╔════════════════════════════════════════╗");
    Console.WriteLine("║     HOSPITAL MANAGEMENT SYSTEM         ║");
    Console.WriteLine("╠════════════════════════════════════════╣");
    Console.WriteLine("║  [1] Add Patient                      ║");
    Console.WriteLine("║  [2] View All Patients                 ║");
    Console.WriteLine("║  [3] Search Patient by ID             ║");
    Console.WriteLine("║  [4] Update Patient                    ║");
    Console.WriteLine("║  [5] Delete Patient                   ║");
    Console.WriteLine("╠════════════════════════════════════════╣");
    Console.WriteLine("║  [6] Add Doctor                       ║");
    Console.WriteLine("║  [7] View All Doctors                 ║");
    Console.WriteLine("║  [8] Search Doctor by ID              ║");
    Console.WriteLine("║  [9] Update Doctor                    ║");
    Console.WriteLine("║ [10] Delete Doctor                    ║");
    Console.WriteLine("╠════════════════════════════════════════╣");
    Console.WriteLine("║ [11] Exit                             ║");
    Console.WriteLine("╚════════════════════════════════════════╝");
    Console.Write("\nEnter your choice: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("\n⚠ Invalid input! Please enter a number.");
        Console.ReadKey();
        continue;
    }

    switch (choice)
    {
        case 1:
            AddPatient();
            break;
        case 2:
            ViewAllPatients();
            break;
        case 3:
            SearchPatient();
            break;
        case 4:
            UpdatePatient();
            break;
        case 5:
            DeletePatient();
            break;
        case 6:
            AddDoctor();
            break;
        case 7:
            ViewAllDoctors();
            break;
        case 8:
            SearchDoctor();
            break;
        case 9:
            UpdateDoctor();
            break;
        case 10:
            DeleteDoctor();
            break;
        case 11:
            Console.WriteLine("\n👋 Exiting... Goodbye!");
            return;
        default:
            Console.WriteLine("\n⚠ Invalid option! Please choose 1-11.");
            Console.ReadKey();
            break;
    }
}

void AddPatient()
{
    ClearConsole();
    Console.WriteLine("══════════════ ADD NEW PATIENT ══════════════\n");

    Console.Write("Name: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Age: ");
    if (!int.TryParse(Console.ReadLine(), out int age))
    {
        Console.WriteLine("\n⚠ Invalid age! Must be a number.");
        Console.ReadKey();
        return;
    }

    Console.Write("Gender (Male/Female/Other): ");
    string gender = Console.ReadLine() ?? "";

    Console.Write("Diagnosis: ");
    string diagnosis = Console.ReadLine() ?? "";

    var patient = new Patient
    {
        Name = name,
        Age = age,
        Gender = gender,
        Diagnosis = diagnosis,
        AdmissionDate = DateTime.Now
    };

    bool success = patientRepo.AddPatient(patient);
    Console.WriteLine(success ? "\n✅ Patient added successfully!" : "\n❌ Failed to add patient (validation error).");
    Console.ReadKey();
}

void ViewAllPatients()
{
    ClearConsole();
    Console.WriteLine("══════════════ ALL PATIENTS ══════════════\n");

    var patients = patientRepo.GetAllPatients();
    if (patients.Count == 0)
    {
        Console.WriteLine("No patients found.");
    }
    else
    {
        foreach (var p in patients)
        {
            Console.WriteLine($"ID: {p.Id} | Name: {p.Name} | Age: {p.Age} | Gender: {p.Gender}");
            Console.WriteLine($"Diagnosis: {p.Diagnosis} | Admitted: {p.AdmissionDate:yyyy-MM-dd}");
            Console.WriteLine("─────────────────────────────────────────");
        }
        Console.WriteLine($"\nTotal Patients: {patients.Count}");
    }
    Console.ReadKey();
}

void SearchPatient()
{
    ClearConsole();
    Console.WriteLine("══════════════ SEARCH PATIENT ══════════════\n");

    Console.Write("Enter Patient ID: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("\n⚠ Invalid ID! Must be a number.");
        Console.ReadKey();
        return;
    }

    var patient = patientRepo.GetPatientById(id);
    if (patient == null)
    {
        Console.WriteLine($"\n❌ Patient with ID {id} not found.");
    }
    else
    {
        Console.WriteLine($"\n✅ Patient Found:");
        Console.WriteLine($"ID: {patient.Id}");
        Console.WriteLine($"Name: {patient.Name}");
        Console.WriteLine($"Age: {patient.Age}");
        Console.WriteLine($"Gender: {patient.Gender}");
        Console.WriteLine($"Diagnosis: {patient.Diagnosis}");
        Console.WriteLine($"Admission Date: {patient.AdmissionDate:yyyy-MM-dd}");
    }
    Console.ReadKey();
}

void UpdatePatient()
{
    ClearConsole();
    Console.WriteLine("══════════════ UPDATE PATIENT ══════════════\n");

    Console.Write("Enter Patient ID to update: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("\n⚠ Invalid ID! Must be a number.");
        Console.ReadKey();
        return;
    }

    var existing = patientRepo.GetPatientById(id);
    if (existing == null)
    {
        Console.WriteLine($"\n❌ Patient with ID {id} not found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine($"\nCurrent Name: {existing.Name}");
    Console.Write("New Name (press Enter to keep): ");
    string name = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(name)) name = existing.Name;

    Console.Write($"New Age (current: {existing.Age}): ");
    string ageInput = Console.ReadLine() ?? "";
    int age = int.TryParse(ageInput, out int newAge) ? newAge : existing.Age;

    Console.Write($"New Gender (current: {existing.Gender}): ");
    string gender = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(gender)) gender = existing.Gender;

    Console.Write($"New Diagnosis (current: {existing.Diagnosis}): ");
    string diagnosis = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(diagnosis)) diagnosis = existing.Diagnosis;

    var updated = new Patient
    {
        Name = name,
        Age = age,
        Gender = gender,
        Diagnosis = diagnosis,
        AdmissionDate = existing.AdmissionDate
    };

    bool success = patientRepo.UpdatePatient(id, updated);
    Console.WriteLine(success ? "\n✅ Patient updated successfully!" : "\n❌ Update failed (validation error).");
    Console.ReadKey();
}

void DeletePatient()
{
    ClearConsole();
    Console.WriteLine("══════════════ DELETE PATIENT ══════════════\n");

    Console.Write("Enter Patient ID to delete: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("\n⚠ Invalid ID! Must be a number.");
        Console.ReadKey();
        return;
    }

    var existing = patientRepo.GetPatientById(id);
    if (existing == null)
    {
        Console.WriteLine($"\n❌ Patient with ID {id} not found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine($"\nPatient: {existing.Name} (Age: {existing.Age})");
    Console.Write("Are you sure you want to delete? (Y/N): ");
    string confirm = Console.ReadLine() ?? "";

    if (confirm.ToUpper() == "Y")
    {
        bool success = patientRepo.DeletePatient(id);
        Console.WriteLine(success ? "\n✅ Patient deleted successfully!" : "\n❌ Delete failed.");
    }
    else
    {
        Console.WriteLine("\n❌ Delete cancelled.");
    }
    Console.ReadKey();
}

void AddDoctor()
{
    ClearConsole();
    Console.WriteLine("══════════════ ADD NEW DOCTOR ══════════════\n");

    Console.Write("Name: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Specialization: ");
    string specialization = Console.ReadLine() ?? "";

    Console.Write("Contact Number: ");
    string contact = Console.ReadLine() ?? "";

    var doctor = new Doctor
    {
        Name = name,
        Specialization = specialization,
        ContactNumber = contact
    };

    bool success = doctorRepo.AddDoctor(doctor);
    Console.WriteLine(success ? "\n✅ Doctor added successfully!" : "\n❌ Failed to add doctor (validation error).");
    Console.ReadKey();
}

void ViewAllDoctors()
{
    ClearConsole();
    Console.WriteLine("══════════════ ALL DOCTORS ══════════════\n");

    var doctors = doctorRepo.GetAllDoctors();
    if (doctors.Count == 0)
    {
        Console.WriteLine("No doctors found.");
    }
    else
    {
        foreach (var d in doctors)
        {
            Console.WriteLine($"ID: {d.Id} | Name: {d.Name}");
            Console.WriteLine($"Specialization: {d.Specialization} | Contact: {d.ContactNumber}");
            Console.WriteLine("─────────────────────────────────────────");
        }
        Console.WriteLine($"\nTotal Doctors: {doctors.Count}");
    }
    Console.ReadKey();
}

void SearchDoctor()
{
    ClearConsole();
    Console.WriteLine("══════════════ SEARCH DOCTOR ══════════════\n");

    Console.Write("Enter Doctor ID: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("\n⚠ Invalid ID! Must be a number.");
        Console.ReadKey();
        return;
    }

    var doctor = doctorRepo.GetDoctorById(id);
    if (doctor == null)
    {
        Console.WriteLine($"\n❌ Doctor with ID {id} not found.");
    }
    else
    {
        Console.WriteLine($"\n✅ Doctor Found:");
        Console.WriteLine($"ID: {doctor.Id}");
        Console.WriteLine($"Name: {doctor.Name}");
        Console.WriteLine($"Specialization: {doctor.Specialization}");
        Console.WriteLine($"Contact Number: {doctor.ContactNumber}");
    }
    Console.ReadKey();
}

void UpdateDoctor()
{
    ClearConsole();
    Console.WriteLine("══════════════ UPDATE DOCTOR ══════════════\n");

    Console.Write("Enter Doctor ID to update: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("\n⚠ Invalid ID! Must be a number.");
        Console.ReadKey();
        return;
    }

    var existing = doctorRepo.GetDoctorById(id);
    if (existing == null)
    {
        Console.WriteLine($"\n❌ Doctor with ID {id} not found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine($"\nCurrent Name: {existing.Name}");
    Console.Write("New Name (press Enter to keep): ");
    string name = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(name)) name = existing.Name;

    Console.Write($"New Specialization (current: {existing.Specialization}): ");
    string specialization = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(specialization)) specialization = existing.Specialization;

    Console.Write($"New Contact Number (current: {existing.ContactNumber}): ");
    string contact = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(contact)) contact = existing.ContactNumber;

    var updated = new Doctor
    {
        Name = name,
        Specialization = specialization,
        ContactNumber = contact
    };

    bool success = doctorRepo.UpdateDoctor(id, updated);
    Console.WriteLine(success ? "\n✅ Doctor updated successfully!" : "\n❌ Update failed (validation error).");
    Console.ReadKey();
}

void DeleteDoctor()
{
    ClearConsole();
    Console.WriteLine("══════════════ DELETE DOCTOR ══════════════\n");

    Console.Write("Enter Doctor ID to delete: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("\n⚠ Invalid ID! Must be a number.");
        Console.ReadKey();
        return;
    }

    var existing = doctorRepo.GetDoctorById(id);
    if (existing == null)
    {
        Console.WriteLine($"\n❌ Doctor with ID {id} not found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine($"\nDoctor: {existing.Name} ({existing.Specialization})");
    Console.Write("Are you sure you want to delete? (Y/N): ");
    string confirm = Console.ReadLine() ?? "";

    if (confirm.ToUpper() == "Y")
    {
        bool success = doctorRepo.DeleteDoctor(id);
        Console.WriteLine(success ? "\n✅ Doctor deleted successfully!" : "\n❌ Delete failed.");
    }
    else
    {
        Console.WriteLine("\n❌ Delete cancelled.");
    }
    Console.ReadKey();
}