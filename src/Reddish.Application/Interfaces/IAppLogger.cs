using System;

namespace Reddish.Application.Interfaces;

public interface IAppLogger<T>
{
    void LogInformation(string message);

    void LogWarning(string message);

    void LogError(string message, Exception exception);
}