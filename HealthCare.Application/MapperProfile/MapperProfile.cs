using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using HealthCare.Application.RRModel.About;
using HealthCare.Application.RRModel.AppFile;
using HealthCare.Application.RRModel.Appointment;
using HealthCare.Application.RRModel.Auth;
using HealthCare.Application.RRModel.ChatMessage;
using HealthCare.Application.RRModel.Contact;
using HealthCare.Application.RRModel.ContactInfo;
using HealthCare.Application.RRModel.Doctor;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.RRModel.Payment;
using HealthCare.Application.RRModel.Prescription;
using HealthCare.Application.RRModel.PrescriptionItem;
using HealthCare.Application.RRModel.ServicesProvide;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.MapperProfile
{
    public class UserProfile:Profile
    {
        public UserProfile()
        {
            CreateMap<SignUpRequest,User>().ReverseMap();
            CreateMap<User,SignUpResponse>().ReverseMap();
        }

        public class DoctorProfile:Profile
        {
            public DoctorProfile()
            {
                CreateMap<DoctorRequest, User>().ReverseMap();
                CreateMap<DoctorRequest, Doctor>().ReverseMap();
                CreateMap<Doctor, DoctorResponse>().ReverseMap();
                CreateMap<DoctorAppointmentResponse, Doctor>().ReverseMap();
                CreateMap<DoctorAppointmentUpdateStatus, Doctor>().ReverseMap();
                CreateMap<DoctorUpdateRequest, Doctor>().ReverseMap();
                CreateMap<DoctorCardResponse, Doctor>().ReverseMap();
            }
        }

        public class PatientProfile : Profile
        {
            public PatientProfile()
            {
                CreateMap<PatientRequest, Patient>().ReverseMap();
                CreateMap<Patient, PatientResponse>().ReverseMap();
                CreateMap<PatientAppointmentResponse, Patient>().ReverseMap();
                CreateMap<PatientUpdateRequest, Patient>().ReverseMap();
            }
        }

        public class AppointmentProfile : Profile
        {
            public AppointmentProfile()
            {
                CreateMap<AppointmentRequest, Appointment>().ReverseMap();
                CreateMap<Appointment, AppointmentResponse>().ReverseMap();
            }
        }

        public class AppProfile : Profile
        {
            public AppProfile()
            {
                CreateMap<AppFileResponse, AppFile>().ReverseMap();
            }
        }

        public class PrescriptionProfile : Profile
        {
            public PrescriptionProfile()
            {
                CreateMap<PrescriptionRequest, Prescription>().ReverseMap();
                CreateMap<Prescription, PrescriptionResponse>().ReverseMap();
                CreateMap<PrescriptionUpdateRequest, Prescription>().ReverseMap();
            }
        }

        public class PrescriptionItemProfile : Profile
        {
            public PrescriptionItemProfile()
            {
                CreateMap<PrescriptionItemRequest, PrescriptionItem>().ReverseMap();
                CreateMap<PrescriptionItem, PrescriptionItemResponse>().ReverseMap();
            }
        }

        public class ChatMessageProfile:Profile
        {
            public ChatMessageProfile()
            {
                CreateMap<ChatMessageRequest, ChatMessage>().ReverseMap();
                CreateMap<ChatMessage,ChatMessageResponse>().ReverseMap();
            }
        }


        public class PaymentProfile : Profile
        {
            public PaymentProfile()
            {
                CreateMap<Payment,PaymentResponse>().ReverseMap();
            }
        }

        public class ContactProfile : Profile
        {
            public ContactProfile()
            {
                CreateMap<ContactRequest, Contact>().ReverseMap();
                CreateMap<Contact, ContactResponse>().ReverseMap();
                CreateMap<ContactReplyRequest, Contact>().ReverseMap();
            }
        }

        public class AboutProfile : Profile
        {
            public AboutProfile()
            {
                CreateMap<AboutRequest, About>().ReverseMap();
                CreateMap<About, AboutResponse>().ReverseMap();
                CreateMap<AboutUpdateRequest, About>().ReverseMap();
            }
        }


        public class ContactInfoProfile : Profile
        {
            public ContactInfoProfile()
            {
                CreateMap<ContactInfoRequest, ContactInfo>().ReverseMap();
                CreateMap<ContactInfo, ContactInfoResponse>().ReverseMap();
                CreateMap<ContactUpdateRequest, ContactInfo>().ReverseMap();
            }
        }

        public class ServicesProvideProfile : Profile
        {
            public ServicesProvideProfile()
            {
                CreateMap<ServicesProvideRequest, ServicesProvide>().ReverseMap();
                CreateMap<ServicesProvide, ServicesProvideResponse>().ReverseMap();
                CreateMap<ServicesProvideUpdateRequest, ServicesProvide>().ReverseMap();
            }
        }
    }
}
