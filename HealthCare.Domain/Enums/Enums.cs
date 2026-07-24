using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Domain.Enums
{
    public enum UserRole
    {
        Admin=1,
        Doctor=2,
        Patient=3
    }
    public enum Gender
    {
        Male=1,
        Female=2
    }
    public enum AppointmentStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        Completed = 4,
        Cancelled = 5
    }
    public enum AppModule
    {
       Patient=1,
       Doctor=2
    }
    public enum PaymentStatus
    {
        Pending = 1,
        Success = 2,
        Failed = 3
    }
}
