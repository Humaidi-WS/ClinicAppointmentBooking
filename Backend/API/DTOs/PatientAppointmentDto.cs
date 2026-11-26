namespace ClinicAppointmentBooking.API.DTOs;

public record PatientAppointmentDto(int AppointmentId, int DoctorId, string DoctorName, string DoctorSpecialty, DateTime StartTime, string AppointmentStatus);
