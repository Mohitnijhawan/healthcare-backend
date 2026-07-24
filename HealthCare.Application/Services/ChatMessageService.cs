using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using HealthCare.Application.Abstraction.Identity;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.RRModel.ChatMessage;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;
using HealthCare.Domain.Enums;

namespace HealthCare.Application.Services
{
    public class ChatMessageService(IChatMessageRepository chatMessageRepository,IHttpContextService httpContextService,IAuthRepository authRepository,IDoctorRepository doctorRepository,IAppointmentRepository appointmentRepository,IPatientRepository patientRepository,IUnitOfWork unitOfWork,IMapper mapper,IChatService chatService,IChatClearHistoryRepository chatClearHistoryRepository) : IChatMessageService
    {
        public async Task<Result<string>> ClearChat(Guid appointmentId)
        {
            var userId = httpContextService.GetUserId();

            var appointment = await appointmentRepository.GetByIdAsync(appointmentId);

            if (appointment is null)
            {
                return Result<string>.Failure("Appointment not found.", 404);
            }

            if (appointment.PatientId != userId && appointment.DoctorId != userId)
            {
                return Result<string>.Failure("You are not authorized to clear this chat.", 403);
            }

            var result = await chatClearHistoryRepository.ClearChat(appointmentId, userId);

            if (!result)
            {
                return Result<string>.Failure("Unable to clear chat.", 400);
            }

            return Result<string>.Success("Chat cleared successfully.");
        }

        public async Task<Result<IEnumerable<ChatMessageResponse>>> GetMessages(Guid appointmentId)
        {
            var userId = httpContextService.GetUserId();

            var appointment = await appointmentRepository.GetByIdAsync(appointmentId);

            if (appointment is null)
            {
                return Result<IEnumerable<ChatMessageResponse>>
                    .Failure("Appointment not found.", 404);
            }

            var patient = await patientRepository.GetByUserIdAsync(userId);
            var doctor = await doctorRepository.GetByUserIdAsync(userId);

            if ((patient == null || appointment.PatientId != patient.Id) &&
                (doctor == null || appointment.DoctorId != doctor.Id))
            {
                return Result<IEnumerable<ChatMessageResponse>>
                    .Failure("Unauthorized.", 403);
            }

            var messages = await chatMessageRepository
                .GetMessagesByAppointmentId(appointmentId);

            return Result<IEnumerable<ChatMessageResponse>>
                .Success(messages,"Chats Fetched Successfully",200);
        }

        public async Task<Result<string>> MarkMessageAsRead(Guid appointmentId)
        {
            var userId = httpContextService.GetUserId();

            
            var senderUserId = await chatMessageRepository
                .GetUnreadMessageSenderUserId(appointmentId, userId);

            var isUpdated = await chatMessageRepository
                .MarkAsRead(appointmentId, userId);

            if (!isUpdated)
            {
                return Result<string>.Failure(
                    "No unread messages found",
                    404
                );
            }

            if (senderUserId != Guid.Empty)
            {
                await chatService.MessageSeenAsync(senderUserId.Value, appointmentId);
            }

            return Result<string>.Success(
                "Messages marked as read"
            );
        }

        public async Task<Result<ChatMessageResponse>> SendMessage(ChatMessageRequest model)
        {
            var userId = httpContextService.GetUserId();

            if (string.IsNullOrWhiteSpace(model.Message))
            {
                return Result<ChatMessageResponse>.Failure("Message cannot be empty.", 400);
            }

            var appointment = await appointmentRepository.GetByIdAsync(model.AppointmentId);

            if (appointment == null)
            {
                return Result<ChatMessageResponse>.Failure("Appointment not found.", 404);
            }

            if (appointment.Status != AppointmentStatus.Approved)
            {
                return Result<ChatMessageResponse>.Failure(
                    "Chat is available once the appointment is approved.",
                    400);
            }

            var patient = await patientRepository.GetByUserIdAsync(userId);
            var doctor = await doctorRepository.GetByUserIdAsync(userId);
           

            Guid receiverUserId;

            if (patient != null && appointment.PatientId == patient.Id)
            {
                var doctorEntity = await doctorRepository.GetByIdAsync(appointment.DoctorId);

                if (doctorEntity == null)
                {
                    return Result<ChatMessageResponse>.Failure("Doctor not found.", 404);
                }

                receiverUserId = doctorEntity.UserId;
            }
            else if (doctor != null && appointment.DoctorId == doctor.Id)
            {
                var patientEntity = await patientRepository.GetByIdAsync(appointment.PatientId);

                if (patientEntity == null)
                {
                    return Result<ChatMessageResponse>.Failure("Patient not found.", 404);
                }

                receiverUserId = patientEntity.UserId;
            }
            else
            {
                return Result<ChatMessageResponse>.Failure("Unauthorized.", 403);
            }

            var sender = await authRepository.GetByIdAsync(userId);

            if (sender == null)
            {
                return Result<ChatMessageResponse>.Failure("Sender not found.", 404);
            }

            var chatMessage = new ChatMessage
            {
                AppointmentId = appointment.Id,
                SenderUserId = userId,
                ReceiverUserId = receiverUserId,
                Message = model.Message.Trim(),
                SendAt = DateTimeOffset.UtcNow,
                IsRead = false
            };

            await chatMessageRepository.AddAsync(chatMessage);
            await unitOfWork.SaveChangesAsync();

            var response = mapper.Map<ChatMessageResponse>(chatMessage);
            response.SenderName = sender.FullName;
            await chatService.SendMessageAsync(receiverUserId,response);

           return Result<ChatMessageResponse>.Success(response,"Chat Added",201);
        }
    }
}
