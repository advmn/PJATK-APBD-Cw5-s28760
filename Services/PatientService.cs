using Microsoft.EntityFrameworkCore;
using WebAppHospital.Data;
using WebAppHospital.DTOs;
using WebAppHospital.Common;
using WebAppHospital.Models;

namespace WebAppHospital.Services;

public class PatientService : IPatientService
{
    private readonly AppDbContext _db;

    public PatientService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<PatientDto>> GetPatientsAsync(string? search)
    {
        var query = _db.Patients
            .Include(p => p.Admissions)
                .ThenInclude(a => a.Ward)
            .Include(p => p.BedAssignments)
                .ThenInclude(ba => ba.Bed)
                    .ThenInclude(b => b.BedType)
            .Include(p => p.BedAssignments)
                .ThenInclude(ba => ba.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(r => r.Ward)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            string pattern = $"%{search}%";
            query = query.Where(p =>
                EF.Functions.Like(p.FirstName, pattern) ||
                EF.Functions.Like(p.LastName, pattern));
        }

        var patients = await query.ToListAsync();

        return patients.Select(p => new PatientDto
        {
            Pesel = p.Pesel,
            FirstName = p.FirstName,
            LastName = p.LastName,
            Age = p.Age,
            Sex = p.Sex ? "Male" : "Female",

            Admissions = p.Admissions.Select(a => new AdmissionDto
            {
                Id = a.Id,
                AdmissionDate = a.AdmissionDate,
                DischargeDate = a.DischargeDate,
                Ward = new WardDto
                {
                    Id = a.Ward.Id,
                    Name = a.Ward.Name,
                    Description = a.Ward.Description
                }
            }).ToList(),

            BedAssignments = p.BedAssignments.Select(ba => new BedAssignmentDto
            {
                Id = ba.Id,
                From = ba.From,
                To = ba.To,
                Bed = new BedDto
                {
                    Id = ba.Bed.Id,
                    BedType = new BedTypeDto
                    {
                        Id = ba.Bed.BedType.Id,
                        Name = ba.Bed.BedType.Name,
                        Description = ba.Bed.BedType.Description
                    },
                    Room = new RoomDto
                    {
                        Id = ba.Bed.Room.Id,
                        HasTv = ba.Bed.Room.HasTv,
                        Ward = new WardDto
                        {
                            Id = ba.Bed.Room.Ward.Id,
                            Name = ba.Bed.Room.Ward.Name,
                            Description = ba.Bed.Room.Ward.Description
                        }
                    }
                }
            }).ToList()
        });
    }

    public async Task<ServiceResult> AssignBedAsync(string pesel, BedAssignmentRequestDto dto)
    {
        var patient = await _db.Patients
            .FirstOrDefaultAsync(p => p.Pesel == pesel);

        if (patient is null)
            return ServiceResult.Fail(
                $"Patient with PESEL {pesel} was not found.",
                statusCode: 404);

        var ward = await _db.Wards
            .FirstOrDefaultAsync(w => w.Name == dto.Ward);

        if (ward is null)
            return ServiceResult.Fail(
                $"Ward '{dto.Ward}' was not found.",
                statusCode: 404);

        var bedType = await _db.BedTypes
            .FirstOrDefaultAsync(bt => bt.Name == dto.BedType);

        if (bedType is null)
            return ServiceResult.Fail(
                $"Bed type '{dto.BedType}' was not found.",
                statusCode: 404);

        var toDate = dto.To ?? DateTime.MaxValue;

        var availableBed = await _db.Beds
            .Where(b =>
                b.BedTypeId == bedType.Id &&
                b.Room.WardId == ward.Id &&
                !b.BedAssignments.Any(ba =>
                    ba.From < toDate &&
                    (ba.To == null || ba.To > dto.From)))
            .FirstOrDefaultAsync();

        if (availableBed is null)
            return ServiceResult.Fail(
                $"No available bed of type '{dto.BedType}' in ward '{dto.Ward}' for the given period.",
                statusCode: 404);

        _db.BedAssignments.Add(new BedAssignment
        {
            PatientPesel = pesel,
            BedId = availableBed.Id,
            From = dto.From,
            To = dto.To
        });

        await _db.SaveChangesAsync();
        return ServiceResult.Ok(statusCode: 201);
    }
}