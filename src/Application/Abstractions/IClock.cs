namespace Sinistros.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
