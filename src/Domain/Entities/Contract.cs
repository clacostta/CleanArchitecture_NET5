using Sinistros.Domain.Enums;
using Sinistros.Domain.Exceptions;

namespace Sinistros.Domain.Entities;

public sealed class Contract
{
    private static readonly IReadOnlyDictionary<ContractStatus, ContractStatus[]> AllowedTransitions =
        new Dictionary<ContractStatus, ContractStatus[]>
        {
            [ContractStatus.Draft] = [ContractStatus.EmAnalise],
            [ContractStatus.EmAnalise] = [ContractStatus.EmAprovacao, ContractStatus.Rejeitado],
            [ContractStatus.EmAprovacao] = [ContractStatus.Aprovado, ContractStatus.Rejeitado],
            [ContractStatus.Aprovado] = [ContractStatus.Encerrado],
            [ContractStatus.Rejeitado] = [ContractStatus.EmAnalise],
            [ContractStatus.Encerrado] = []
        };

    public Guid Id { get; private set; }

    public string Titulo { get; private set; }

    public string NumeroSinistro { get; private set; }

    public string Empresa { get; private set; }

    public ContractStatus Status { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public Contract(Guid id, string titulo, string numeroSinistro, string empresa)
    {
        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        Titulo = GuardRequired(titulo, nameof(titulo));
        NumeroSinistro = GuardRequired(numeroSinistro, nameof(numeroSinistro));
        Empresa = GuardRequired(empresa, nameof(empresa));
        Status = ContractStatus.Draft;
        CreatedAtUtc = DateTimeOffset.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public bool CanTransitionTo(ContractStatus newStatus)
        => AllowedTransitions[Status].Contains(newStatus);

    public bool TransitionTo(ContractStatus newStatus, DateTimeOffset changedAtUtc)
    {
        if (newStatus == Status)
        {
            return false;
        }

        if (!CanTransitionTo(newStatus))
        {
            throw new DomainRuleViolationException($"Transição inválida: {Status} -> {newStatus}.");
        }

        Status = newStatus;
        UpdatedAtUtc = changedAtUtc;
        return true;
    }

    private static string GuardRequired(string value, string argumentName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", argumentName);
        }

        return value.Trim();
    }
}
