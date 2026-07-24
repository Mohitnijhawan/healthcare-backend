using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.RRModel.Doctor;
using HealthCare.Domain.Entities;
using HealthCare.Persistance.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Persistance.Repository
{
    public class DoctorRepository(HealthCareDbContext context) : BaseRepository<Doctor>(context), IDoctorRepository
    {
        public async Task<IEnumerable<DoctorCardResponse>> GetAllDoctors()
        {
            var query = $@"SELECT
                    D.Id AS DoctorId,
                    U.FullName AS FullName,
                    D.Specialization,
                    D.ExperienceYears,
                    D.ConsultationFee,
                    AF.FilePath
                FROM Doctors D
                INNER JOIN Users U
                    ON D.UserId = U.Id
                        LEFT JOIN AppFiles AF
                    ON AF.EntityId = D.Id";
            return await QueryAsync<DoctorCardResponse>(query);
        }

        public async Task<IEnumerable<DoctorCardResponse>> GetAllDoctorsForPagination(int pageNo, int pageSize)
        {
            var query = @$"
        SELECT
            D.Id AS DoctorId,
            U.FullName,
            D.Specialization,
            D.ExperienceYears,
            D.ConsultationFee,
            AF.FilePath
        FROM Doctors D
        INNER JOIN Users U
            ON D.UserId = U.Id
        LEFT JOIN AppFiles AF
            ON AF.EntityId = D.Id
        ORDER BY U.FullName ASC
        OFFSET {pageNo - 1} * {pageSize} ROWS
        FETCH NEXT {pageSize} ROWS ONLY;";

            return await QueryAsync<DoctorCardResponse>(
                query,
                new
                {
                    PageNo = pageNo,
                    PageSize = pageSize
                });
        }

        public async Task<Doctor?> GetByUserIdAsync(Guid userId)
        {
            return await context.Doctors
                .FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task<IEnumerable<DoctorAppointmentResponse>> GetDoctorAppointments(Guid id)
        {
            var query = $@"SELECT
                            A.Id AS AppointmentId,
                            A.Status,
                            A.Symptoms,
                            A.AppointmentDate,
                             P.Gender,P.Age,
                            U.FullName AS PatientName,
                        AF.FilePath AS PatientImage
                        FROM Appointments A
                        INNER JOIN Patients P ON A.PatientId = P.Id
                        INNER JOIN Users U ON P.UserId = U.Id
                        LEFT JOIN AppFiles AF
                        ON AF.EntityId = P.Id
                        WHERE A.DoctorId = @id
                        ORDER BY A.AppointmentDate DESC";

            return await QueryAsync<DoctorAppointmentResponse>(query, new {id});
        }

        public async Task<DoctorResponse> GetDoctors(Guid userId)
        {
            var query = $@"SELECT
                    D.Id AS Id,
                    U.FullName AS FullName,
                    U.Email AS Email,
                    D.ContactNumber,
                    D.Specialization,
                    D.ExperienceYears,
                    D.ConsultationFee,
                    AF.FilePath
                FROM Doctors D
                INNER JOIN Users U
                    ON D.UserId = U.Id
                        LEFT JOIN AppFiles AF
                    ON AF.EntityId = D.Id
                      WHERE D.UserId = @userId";

            return (await FirstOrDefaultAsync<DoctorResponse>(query, new { userId }))!;
        }

        public async Task<IEnumerable<DoctorCardResponse>> GetDoctorsByName(string name)
                {
                      var query = $@" SELECT
                    D.Id,
                    U.FullName,
                    U.Email,
                    D.Specialization,
                    D.ExperienceYears,
                    D.ConsultationFee,
                    AF.FilePath
                FROM Doctors D
                INNER JOIN Users U
                    ON D.UserId = U.Id
                    Left JOIN AppFiles AF
                    ON AF.EntityId=D.Id
                   WHERE u.FullName LIKE '%' + @Name + '%'";

            return await QueryAsync<DoctorCardResponse>(
               query,
               new { name });

        }

        public async Task<IEnumerable<DoctorCardResponse>> GetDoctorsBySpecialization(string specialization)
        {
            var query = @"
        SELECT
            D.Id,
            U.FullName,
            U.Email,
            D.Specialization,
            D.ExperienceYears,
            D.ConsultationFee,
            AF.FilePath
        FROM Doctors D
        INNER JOIN Users U
            ON D.UserId = U.Id
Left JOIN AppFiles AF
ON AF.EntityId=D.Id
        WHERE D.Specialization = @specialization";

            return await QueryAsync<DoctorCardResponse>(
                query,
                new { specialization });
        }

        public async Task<IEnumerable<string>> GetSpecializations()
        {
            var query = $@"Select Distinct Specialization from Doctors";
            return await QueryAsync<string>(query);
        }
    }
}
