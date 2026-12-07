using System;
using System.Collections.Generic;
using System.Linq;

namespace ECommerce.Shared.Common
{
    /// <summary>
    /// Outcome of a service call. Services never throw for expected failures; they
    /// return a failed result and the controller turns it into the matching status code.
    /// </summary>
    public class Result<T>
    {
        public bool IsSuccess { get; private init; }
        public T? Value { get; private init; }
        public ErrorKind ErrorKind { get; private init; } = ErrorKind.None;
        public IReadOnlyList<ApiError> Errors { get; private init; } = Array.Empty<ApiError>();

        public static Result<T> Ok(T value) => new() { IsSuccess = true, Value = value };

        public static Result<T> Fail(ErrorKind kind, params ApiError[] errors) => new()
        {
            IsSuccess = false,
            ErrorKind = kind,
            Errors = errors
        };

        public static Result<T> NotFound(string message) =>
            Fail(ErrorKind.NotFound, new ApiError { Message = message });

        public static Result<T> Validation(params ApiError[] errors) => Fail(ErrorKind.Validation, errors);

        public static Result<T> Validation(string field, string message) =>
            Fail(ErrorKind.Validation, new ApiError { Field = field, Message = message });

        public static Result<T> Conflict(string message) =>
            Fail(ErrorKind.Conflict, new ApiError { Message = message });

        public static Result<T> Unauthorized(string message) =>
            Fail(ErrorKind.Unauthorized, new ApiError { Message = message });

        public Result<T> WithErrors(IEnumerable<ApiError> errors)
        {
            var list = errors.ToList();
            return new Result<T>
            {
                IsSuccess = false,
                ErrorKind = list.Count > 0 ? ErrorKind.Validation : ErrorKind,
                Errors = list
            };
        }
    }
}
