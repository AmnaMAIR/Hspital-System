using HospitalSystem.Models;

namespace HospitalSystem.Data;

public class PatientRepository
{
    private readonly List<Patient> _patients = new();
    private int _nextId = 1;

    public bool AddPatient(Patient p)
    {
        if (string.IsNullOrWhiteSpace(p.Name))
            return false;
        if (p.Age < 0)
            return false;

        p.Id = _nextId++;
        _patients.Add(p);
        return true;
    }

    public List<Patient> GetAllPatients() => new(_patients);

    public Patient? GetPatientById(int id) => _patients.FirstOrDefault(p => p.Id == id);

    public bool UpdatePatient(int id, Patient updatedP)
    {
        var patient = _patients.FirstOrDefault(p => p.Id == id);
        if (patient == null)
            return false;

        if (string.IsNullOrWhiteSpace(updatedP.Name))
            return false;
        if (updatedP.Age < 0)
            return false;

        patient.Name = updatedP.Name;
        patient.Age = updatedP.Age;
        patient.Gender = updatedP.Gender;
        patient.Diagnosis = updatedP.Diagnosis;
        patient.AdmissionDate = updatedP.AdmissionDate;
        return true;
    }

    public bool DeletePatient(int id)
    {
        var patient = _patients.FirstOrDefault(p => p.Id == id);
        if (patient == null)
            return false;

        _patients.Remove(patient);
        return true;
    }
}