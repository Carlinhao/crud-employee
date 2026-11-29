using System;
using System.Globalization;

namespace employers.application.Exceptions.RegraNegocio;

public class RegranegocioException : Exception
{
    public RegranegocioException()
    {
    }

    public RegranegocioException(string message) : base(message)
    {
    }

    public RegranegocioException(string message, params object[] args)
        : base(string.Format(CultureInfo.CurrentCulture, message, args))
    {
    }

    public RegranegocioException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}