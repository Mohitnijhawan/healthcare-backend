using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.RRModel.PrescriptionItem
{
    public class PrescriptionItemRequest
    {
        public string MedicineName { get; set; } = string.Empty;

        public string Dosage { get; set; } = string.Empty;

        public string Frequency { get; set; } = string.Empty;

        public string Duration { get; set; } = string.Empty;
    }
}
