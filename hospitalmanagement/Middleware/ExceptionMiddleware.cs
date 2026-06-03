using hospitalmanagement.Exceptions;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace hospitalmanagement.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }

            // ================= DOMAIN EXCEPTIONS =================
            catch (NotFoundException ex)
            {
                await HandleException(context, ex.Message, StatusCodes.Status404NotFound);
            }

            catch (ValidationException ex)
            {
                await HandleException(context, ex.Message, StatusCodes.Status400BadRequest);
            }

            catch (ConflictException ex)
            {
                await HandleException(context, ex.Message, StatusCodes.Status409Conflict);
            }

            // ================= SQL EXCEPTIONS =================
            catch (SqlException ex)
            {
                string message = ex.Number switch
                {
                    50001 => "Patient code already exists.",
                    50002 => "Phone number already exists.",
                    50003 => "Email already exists.",

                    2627 => "Duplicate value found.",
                    2601 => "Duplicate value found.",
                    547  => "Foreign key constraint violation.",

                    // Appointment errors
                    50021 => "Patient not found or inactive.",
                    50022 => "Doctor unavailable.",
                    50023 => "Appointment date cannot be a past date.",
                    50024 => "Patient already has a scheduled appointment.",
                    50025 => "Appointment not found.",
                    50026 => "Only scheduled appointments can be cancelled.",
                    50027 => "Appointment not found.",

                    _ => "A database error occurred."
                };

                await HandleException(context, message, StatusCodes.Status400BadRequest);
            }

            // ================= UNKNOWN EXCEPTIONS =================
            // FIX 3: Do not expose ex.Message — return generic message
            catch (Exception)
            {
                await HandleException(
                    context,
                    "An unexpected error occurred. Please try again later.",
                    StatusCodes.Status500InternalServerError);
            }
        }

        // ================= RESPONSE HANDLER =================
        private async Task HandleException(
            HttpContext context,
            string message,
            int statusCode)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var response = new
            {
                success = false,
                message = message,
                statusCode = statusCode
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
