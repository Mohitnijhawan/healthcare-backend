using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.PrescriptionItem;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Abstraction.IRepository
{
    public interface IPrescriptionItemRepository:IBaseRepository<PrescriptionItem>
    {
        Task<IEnumerable<PrescriptionItemResponse>>
   GetPrescriptionItems(Guid prescriptionId);

        Task DeleteByPrescriptionId(Guid prescriptionId);
    }
}
