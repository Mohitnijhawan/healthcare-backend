using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.Common.StaticContent
{
    public static class WelcomeEmailContent
    {
        public const string Name = "[NAME]";
        public const string LoginUrl = "[LOGINURL]";
        public const string Subject = "Welcome to HealthCare";
    }

    public static class ForgotPasswordContent
    {
        public const string Name = "[NAME]";
        public const string Otp = "[OTP]";
        public const string Subject = "Reset Your Password";
    }

    public static class ContactReplyContent
    {
        public const string Name = "[NAME]";
        public const string ReplyMessage = "[REPLYMESSAGE]";
        public const string Subject = "Response from HealthCare Support";
    }

}
