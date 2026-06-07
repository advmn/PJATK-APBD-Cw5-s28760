using WebAppHospital.Common;
using WebAppHospital.DTOs;

namespace WebAppHospital.Services;

public interface IPatientService
{
    Task<IEnumerable<PatientDto>> GetPatientsAsync(string? search);
    Task<ServiceResult> AssignBedAsync(string pesel, BedAssignmentRequestDto dto);
}