using System;
using System.Collections.Generic;
using AutoMapper;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.RRModel.Payment;
using HealthCare.Application.Utility;
using HealthCare.Domain.Enums;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Razorpay.Api;


using PaymentEntity = HealthCare.Domain.Entities.Payment;


namespace HealthCare.Application.Services
{
    public class PaymentService(
        IPaymentRepository paymentRepository,
        IMapper mapper,
        IUnitOfWork unitOfWork,
        IDoctorRepository doctorRepository,
        IAppointmentRepository appointmentRepository,
        IConfiguration configuration
    ) : IPaymentService
    {


        public async Task<Result<PaymentResponse>> CreatePayment(Guid id)
        {

            var appointment = await appointmentRepository
                .GetByIdAsync(id);

            var doctor = await doctorRepository.GetByIdAsync(appointment.DoctorId);



            if (appointment is null)
            {
                return Result<PaymentResponse>.Failure(
                    "Appointment not found"
                );
            }


            if (doctor is null)
            {
                return Result<PaymentResponse>.Failure(
                    "Doctor information not found"
                );
            }



            var keyId = configuration["Razorpay:KeyId"];

            var keySecret = configuration["Razorpay:SecretKey"];


            if (string.IsNullOrEmpty(keyId) || string.IsNullOrEmpty(keySecret))
            {
                return Result<PaymentResponse>.Failure(
                    "Razorpay configuration missing"
                );
            }



            RazorpayClient client = new RazorpayClient(
                keyId,
                keySecret
            );



            var options = new Dictionary<string, object>
            {
                {
                    "amount",
                    doctor.ConsultationFee * 100
                },

                {
                    "currency",
                    "INR"
                },

                {
                    "receipt",
                    Guid.NewGuid().ToString()
                }
            };


                
            Order order = client.Order.Create(options);



            var payment = new PaymentEntity
            {
                AppointmentId = appointment.Id,

                Amount = doctor.ConsultationFee,

                Status = PaymentStatus.Pending,

                RazorpayOrderId = order["id"].ToString()
            };



            await paymentRepository.AddAsync(payment);

            await unitOfWork.SaveChangesAsync();



            var response = new PaymentResponse
            {
                OrderId = order["id"].ToString(),

                KeyId = keyId,

                Amount = doctor.ConsultationFee
            };

            return Result<PaymentResponse>.Success(response);

        }



        public async Task<Result<bool>> VerifyPayment(VerifyPaymentRequest model)
        {
            var payment = await paymentRepository.GetByOrderIdAsync(
                model.RazorpayOrderId
            );

            if (payment is null)
            {
                return Result<bool>.Failure("Payment not found");
            }


            Dictionary<string, string> attributes = new()
    {
        {
            "razorpay_order_id",
            model.RazorpayOrderId
        },
        {
            "razorpay_payment_id",
            model.RazorpayPaymentId
        },
        {
            "razorpay_signature",
            model.RazorpaySignature
        }
    };


            Utils.verifyPaymentSignature(attributes);


            payment.RazorpayPaymentId = model.RazorpayPaymentId;

            payment.RazorpaySignature = model.RazorpaySignature;

            payment.Status = PaymentStatus.Success;


            await paymentRepository.UpdateAsync(payment);

            await unitOfWork.SaveChangesAsync();


            return Result<bool>.Success(true);
        }
    }
}
    
