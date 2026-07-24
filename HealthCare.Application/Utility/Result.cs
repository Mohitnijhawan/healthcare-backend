using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Application.Utility
{
    public class Result<T>
    {
        public T? Data {  get; set; }

        public string Message { get; set; } = string.Empty;

        public int StatusCode { get; set; }

        public ProblemDetails ProblemDetails { get; set; }

        public bool IsSuccess => ProblemDetails is null;

        public Result(T?data=default,int statusCode=StatusCodes.Status200OK)
        {
            Data=data;
            StatusCode=statusCode;
        }

        public Result(ProblemDetails problemDetails)
        {
            ProblemDetails=problemDetails;
        }


        //SUCESS METHODS
        public static Result<T> Success(T? data)
        {
            return new Result<T>()
            {
                Data=data
            };
        }

        public static Result<T> Success(T? data,string message)
        {
            return new Result<T>
            {
                Data= data,
                Message=message
            };
        }

        public static Result<T> Success(string message,int statusCode)
        {
            return new Result<T>
            {
                
                Message = message,
                StatusCode=statusCode
            };
        }

        public static Result<T> Success(T? data, string message,int statusCode)
        {
            return new Result<T>
            {
                Data = data,
                Message = message,
                StatusCode=statusCode
            };
        }

        //Failure Methods
        public static Result<T> Failure(ProblemDetails problemDetails)
        {
            var details = new ProblemDetails()
            {
                Detail = problemDetails.Detail,
                Instance = problemDetails.Instance,
                Status = problemDetails.Status,
                Title = problemDetails.Title,
                Type = problemDetails.Type,
            };
            return new Result<T>(details);
            
        }

        public static Result<T> Failure(string message,int statusCode=StatusCodes.Status500InternalServerError)
        {
            var details = new ProblemDetails()
            {
              
                Status = statusCode,
                Title = message
               
            };

            return new Result<T>(details);
        }

    }
}
