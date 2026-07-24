using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.PrescriptionItem;

namespace HealthCare.Application.RRModel.Prescription
{
    public class PrescriptionUpdateRequest
    {
        public Guid PrescriptionId { get; set; }

        public string Diagnosis { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public List<PrescriptionItemRequest> Medicines { get; set; } = new();
    }
}
