namespace ClinicAppointmentBooking.API.DTO;


public record CancelAppointmentRequest(int AppointmentId, int PatientId);
public record CancelAppointmentResponse(string Message);
