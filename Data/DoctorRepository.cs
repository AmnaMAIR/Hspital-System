using HospitalSystem.Models;

namespace HospitalSystem.Data;

public class DoctorRepository
{
    private readonly List<Doctor> _doctors = new();
    private int _nextId = 1;

    public bool AddDoctor(Doctor d)
    {
        if (string.IsNullOrWhiteSpace(d.Name))
            return false;
        if (string.IsNullOrWhiteSpace(d.Specialization))
            return false;

        d.Id = _nextId++;
        _doctors.Add(d);
        return true;
    }

    public List<Doctor> GetAllDoctors() => new(_doctors);

    public Doctor? GetDoctorById(int id) => _doctors.FirstOrDefault(d => d.Id == id);

    public bool UpdateDoctor(int id, Doctor updatedD)
    {
        var doctor = _doctors.FirstOrDefault(d => d.Id == id);
        if (doctor == null)
            return false;

        if (string.IsNullOrWhiteSpace(updatedD.Name))
            return false;
        if (string.IsNullOrWhiteSpace(updatedD.Specialization))
            return false;

        doctor.Name = updatedD.Name;
        doctor.Specialization = updatedD.Specialization;
        doctor.ContactNumber = updatedD.ContactNumber;
        return true;
    }

    public bool DeleteDoctor(int id)
    {
        var doctor = _doctors.FirstOrDefault(d => d.Id == id);
        if (doctor == null)
            return false;

        _doctors.Remove(doctor);
        return true;
    }
}