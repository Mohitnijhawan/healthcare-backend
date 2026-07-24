using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;
using HealthCare.Persistance.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Persistance.Repository
{
    public class PatientRepository(HealthCareDbContext context) : BaseRepository<Patient>(context), IPatientRepository
    {
        public async Task<Patient?> GetByUserIdAsync(Guid userId)
        {
            return await context.Patients.FirstOrDefaultAsync
           (x => x.UserId == userId);
        }

        public async Task<PatientResponse> GetMyProfile(Guid userId)
        {
            var query = $@"SELECT
                        P.Id,
                        U.Email,
                        U.FullName,
                        P.Address,
                        P.ContactNumber,
                        P.Gender,
                        P.Age,
                        AF.FilePath
                    FROM Patients P
                    INNER JOIN Users U
                        ON P.UserId = U.Id
                    LEFT JOIN AppFiles AF
                        ON AF.EntityId = P.Id
                         where P.UserId=@userId"
                        ;

            return (await FirstOrDefaultAsync<PatientResponse>(query,new {userId}))!;
        }

        public async Task<IEnumerable<PatientResponse>> GetPatients()
        {
            var query = $@"Select * from Patients";
            return await QueryAsync<PatientResponse>(query);
        }
    }
}
