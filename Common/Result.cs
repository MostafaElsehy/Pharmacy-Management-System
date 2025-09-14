using System;
using System.Collections.Generic;

namespace Pharmacy_Management_Sysytem.Common
{
    /// <summary>
    /// Represents the result of an operation with success/failure status and optional data
    /// </summary>
    /// <typeparam name="T">The type of data returned</typeparam>
    public class Result<T>
    {
        /// <summary>
        /// Gets or sets whether the operation was successful
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Gets or sets the error message if the operation failed
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets the data returned by the operation
        /// </summary>
        public T Data { get; set; }

        /// <summary>
        /// Gets or sets any additional error details
        /// </summary>
        public string ErrorDetails { get; set; }

        /// <summary>
        /// Initializes a new instance of the Result class
        /// </summary>
        public Result()
        {
            IsSuccess = false;
        }

        /// <summary>
        /// Creates a successful result with data
        /// </summary>
        /// <param name="data">The data to return</param>
        /// <returns>A successful result</returns>
        public static Result<T> Success(T data)
        {
            return new Result<T>
            {
                IsSuccess = true,
                Data = data
            };
        }

        /// <summary>
        /// Creates a failed result with an error message
        /// </summary>
        /// <param name="errorMessage">The error message</param>
        /// <param name="errorDetails">Optional error details</param>
        /// <returns>A failed result</returns>
        public static Result<T> Failure(string errorMessage, string errorDetails = null)
        {
            return new Result<T>
            {
                IsSuccess = false,
                ErrorMessage = errorMessage,
                ErrorDetails = errorDetails
            };
        }
    }

    /// <summary>
    /// Represents the result of an operation without return data
    /// </summary>
    public class Result : Result<object>
    {
        /// <summary>
        /// Creates a successful result
        /// </summary>
        /// <returns>A successful result</returns>
        public static Result Success()
        {
            return new Result
            {
                IsSuccess = true
            };
        }

        /// <summary>
        /// Creates a failed result with an error message
        /// </summary>
        /// <param name="errorMessage">The error message</param>
        /// <param name="errorDetails">Optional error details</param>
        /// <returns>A failed result</returns>
        public static new Result Failure(string errorMessage, string errorDetails = null)
        {
            return new Result
            {
                IsSuccess = false,
                ErrorMessage = errorMessage,
                ErrorDetails = errorDetails
            };
        }
    }
}
