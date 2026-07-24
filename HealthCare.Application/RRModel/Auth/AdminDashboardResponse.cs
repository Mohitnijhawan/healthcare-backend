using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.RRModel.Auth
{
    public class AdminDashboardResponse
    {
        public int TotalDoctors { get; set; }
        public int TotalPatients { get; set; }
        public int TotalAppointments { get; set; }
        public int PendingAppointments { get; set; }
        public int ApprovedAppointments { get; set; }
        public int TotalPrescriptions { get; set; }
    }
}
