using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface INotificationService
    {
        Task SendNotification(string userId, string message);
    }
}
