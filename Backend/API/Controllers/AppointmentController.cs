using ClinicAppointmentBooking.API.DTO;
using ClinicAppointmentBooking.API.DTOs;
using ClinicAppointmentBooking.API.Interfaces;
using ClinicAppointmentBooking.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBooking.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AppointmentsController(IAppointment appointmentService) : ControllerBase
{

    [HttpGet("doctors")]
    [EndpointSummary("Get all doctors")]
    [EndpointDescription("Retrieves all clinic doctors ordered alphabetically by first and last name.")]
    [ProducesResponseType(typeof(List<Doctor>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllDoctors(CancellationToken cancellationToken)
    {
        var doctors = await appointmentService.GetAllDoctorsAsync(cancellationToken);
        return Ok(doctors);
    }

    [HttpGet("dates")]
    [EndpointSummary("Get selectable appointment dates")]
    [EndpointDescription("Returns bookable dates within the next month, excluding weekends (Friday and Saturday).")]
    [ProducesResponseType(typeof(List<DateOnly>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSelectableDates(CancellationToken cancellationToken)
    {
        var dates = await appointmentService.GetDatesAsync(cancellationToken);
        return Ok(dates);
    }


    [HttpGet("doctors/{doctorId:int}/schedule")]
    [EndpointSummary("Get doctor's day schedule")]
    [EndpointDescription("Retrieves 30-minute time slots for a doctor on a given date indicating availability.")]
    [ProducesResponseType(typeof(List<TimeSlotDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDaySchedule(int doctorId, [FromQuery] DateOnly date, CancellationToken cancellationToken)
    {
        var schedule = await appointmentService.GetTimesAsync(doctorId, date, cancellationToken);
        return Ok(schedule);
    }


    [HttpPost("book")]
    [EndpointSummary("Book an appointment")]
    [EndpointDescription("Registers a patient and reserves an appointment slot with a doctor.")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(BookAppointmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> BookAppointment([FromBody] BookAppointmentRequest request, CancellationToken cancellationToken)
    {
        var (success, message, appointment) = await appointmentService.BookAsync(
            request.DoctorId,
            request.StartTime,
            request.PatientFirstName,
            request.PatientLastName,
            request.PatientPhoneNumber,
            request.PatientDateOfBirth,
            cancellationToken);

        if (!success)
            return BadRequest(new ErrorResponse(message));

        return CreatedAtAction(
            nameof(GetPatientAppointments),
            new { patientId = appointment!.PatientId },
            new BookAppointmentResponse(message, appointment!.Id, appointment!.PatientId));
    }


    [HttpGet("patients/{patientId:int}/appointments")]
    [EndpointSummary("Get patient appointments")]
    [EndpointDescription("Retrieves all appointments for a given patient by ID.")]
    [ProducesResponseType(typeof(List<PatientAppointmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPatientAppointments(int patientId, CancellationToken cancellationToken)
    {
        var appointments = await appointmentService.GetPatientAppointmentsAsync(patientId, cancellationToken);
        return Ok(appointments);
    }


    [HttpDelete("cancel")]
    [EndpointSummary("Cancel an appointment")]
    [EndpointDescription("Cancels an upcoming appointment given appointment ID and patient ID.")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(CancelAppointmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CancelAppointment([FromBody] CancelAppointmentRequest request, CancellationToken cancellationToken)
    {
        var (success, message) = await appointmentService.CancelAsync(
            request.AppointmentId,
            request.PatientId,
            cancellationToken);

        if (!success)
            return BadRequest(new ErrorResponse(message));

        return Ok(new CancelAppointmentResponse(message));
    }
}
