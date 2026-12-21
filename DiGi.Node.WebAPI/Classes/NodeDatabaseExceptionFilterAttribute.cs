using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Npgsql;
using System;
using System.Net.Sockets;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Answers 503 with <c>Retry-After</c> when a route of a node controller cannot reach the database (04 §1), instead of the 500 an open that throws would give.
    /// <para>Only a connection that could not be made, broke or timed out is answered so: an error the server itself reports, such as a broken constraint, is a fault and stays a 500.</para>
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class NodeDatabaseExceptionFilterAttribute : ExceptionFilterAttribute
    {
        /// <summary>
        /// Turns the failure of a database connection into the 503 answer.
        /// </summary>
        /// <param name="context">The exception and the request it happened in.</param>
        public override void OnException(ExceptionContext context)
        {
            bool unavailable = context?.Exception switch
            {
                PostgresException postgresException => postgresException.IsTransient,
                NpgsqlException => true,
                SocketException => true,
                TimeoutException => true,
                _ => false,
            };

            if (!unavailable)
            {
                return;
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the database did not answer ({Error}).", nameof(NodeDatabaseExceptionFilterAttribute), context!.Exception.GetType().Name);

            context.Result = Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            context.ExceptionHandled = true;
        }
    }
}
