using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.RRModel.PrescriptionItem;
using HealthCare.Domain.Entities;
using HealthCare.Persistance.Data;

namespace HealthCare.Persistance.Repository
{
    public class PrescriptionItemRepository(HealthCareDbContext context) : BaseRepository<PrescriptionItem>(context), IPrescriptionItemRepository
    {
        public async Task DeleteByPrescriptionId(Guid prescriptionId)
        {
                            var query = $@"DELETE FROM PrescriptionItems
                      WHERE PrescriptionId = @prescriptionId";

             await ExecuteAsync(query,new {prescriptionId});
        }

        public async Task<IEnumerable<PrescriptionItemResponse>> GetPrescriptionItems(Guid prescriptionId)
        {
              var query = $@"SELECT
                        Id,
                        MedicineName,
                        Dosage,
                        Frequency,
                        Duration
                    FROM PrescriptionItems
                    WHERE PrescriptionId = @prescriptionId";

            return await QueryAsync<PrescriptionItemResponse>(
              query,
              new { prescriptionId });
        }
    }
}
