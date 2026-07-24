using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.AI;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.RRModel.Prescription;
using HealthCare.Application.Utility;

namespace HealthCare.Application.Services
{
    public class AIService(IGroqService groqService) : IAIService
    {
        public async Task<Result<string>> ExplainPrescriptionAsync(PatientPrescriptionFullDetailResponse prescription)
        {
                        try
                            {
                                var medicines = string.Join("\n\n",
                                    prescription.Medicines.Select(x =>
                                        $@"Medicine: {x.MedicineName}
                Dosage: {x.Dosage}
                Frequency: {x.Frequency}
                Duration: {x.Duration}")
                                );

                                var prompt = $@"
                You are a professional healthcare assistant.

                Explain the following prescription in simple language for a patient.

                Doctor Name:
                {prescription.DoctorName}

                Diagnosis:
                {prescription.Diagnosis}

                Doctor Notes:
                {prescription.Notes}

                Medicines:
                {medicines}

                Return the response in **Markdown** using this format:

                # Diagnosis
                Explain what the diagnosis means in simple language.

                # Medicines

                For each medicine create a separate section like:

                ## Medicine Name
                - **Purpose:**
                - **Dosage:**
                - **Frequency:**
                - **Duration:**

                # General Precautions
                - Bullet points

                # When to Contact Your Doctor
                - Bullet points

                Rules:
                - Do NOT change any medicine.
                - Do NOT change dosage, frequency, or duration.
                - Do NOT prescribe new medicines.
                - Always advise the patient to follow their doctor's instructions.
                ";

                                var response = await groqService.GetCompletionAsync(prompt);

                                if (string.IsNullOrWhiteSpace(response))
                                {
                                    return Result<string>.Failure("Unable to explain the prescription at this time.", 500);
                                }

                                return Result<string>.Success(response, "Prescription explained successfully.");
                            }
                            catch (Exception)
                            {
                                return Result<string>.Failure("An error occurred while explaining the prescription.", 500);
                            }
                        }

        public async Task<Result<SymptomResponse>> GetSymptomSuggestion(SymptomRequest request)
        {
                            var prompt = $"""
                    You are a healthcare assistant.

                    Patient symptoms:
                    {request.Symptoms}

                    Provide:
                    1. Possible common causes.
                    2. General precautions.
                    3. Advise when to consult a doctor.

                    Do not provide a final diagnosis.
                    """;

            var aiResponse = await groqService.GetCompletionAsync(prompt);

            var response = new SymptomResponse
            {
                Analysis = aiResponse
            };

            return Result<SymptomResponse>.Success(response,"Your Analyze Message",200);
        }
    }
}
