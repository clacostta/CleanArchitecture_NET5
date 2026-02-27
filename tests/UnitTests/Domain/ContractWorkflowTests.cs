using FluentAssertions;
using Sinistros.Domain.Entities;
using Sinistros.Domain.Enums;
using Sinistros.Domain.Exceptions;

namespace Sinistros.UnitTests.Domain;

public sealed class ContractWorkflowTests
{
    [Fact]
    public void New_contract_should_start_in_draft()
    {
        var contract = new Contract(Guid.NewGuid(), "Contrato XPTO", "SN-100", "Empresa A");

        contract.Status.Should().Be(ContractStatus.Draft);
    }

    [Fact]
    public void Should_allow_valid_transition_from_draft_to_em_analise()
    {
        var contract = new Contract(Guid.NewGuid(), "Contrato XPTO", "SN-100", "Empresa A");
        var changed = contract.TransitionTo(ContractStatus.EmAnalise, DateTimeOffset.UtcNow);

        changed.Should().BeTrue();
        contract.Status.Should().Be(ContractStatus.EmAnalise);
    }

    [Fact]
    public void Should_be_idempotent_when_transitioning_to_same_status()
    {
        var now = DateTimeOffset.UtcNow;
        var contract = new Contract(Guid.NewGuid(), "Contrato XPTO", "SN-100", "Empresa A");

        var changed = contract.TransitionTo(ContractStatus.Draft, now);

        changed.Should().BeFalse();
        contract.Status.Should().Be(ContractStatus.Draft);
        contract.UpdatedAtUtc.Should().Be(contract.CreatedAtUtc);
    }

    [Fact]
    public void Should_throw_for_invalid_transition()
    {
        var contract = new Contract(Guid.NewGuid(), "Contrato XPTO", "SN-100", "Empresa A");

        var act = () => contract.TransitionTo(ContractStatus.Aprovado, DateTimeOffset.UtcNow);

        act.Should().Throw<DomainRuleViolationException>();
    }
}
