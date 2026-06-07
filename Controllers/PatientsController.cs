using Microsoft.AspNetCore.Mvc;
using WebAppHospital.DTOs;
using WebAppHospital.Services;

namespace WebAppHospital.Controllers;

[ApiController]
[Route("api/patients")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
        var result = await _patientService.GetPatientsAsync(search);
        return Ok(result);
    }
    
    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AssignBed(
        string pesel,
        [FromBody] BedAssignmentRequestDto dto)
    {
        var result = await _patientService.AssignBedAsync(pesel, dto);

        if (!result.Success)
            return StatusCode(result.StatusCode, result.ErrorMessage);

        return StatusCode(201, "Bed assigned successfully.");
    }
}