using FinanceSystem.Application.Contracts.Gateways;
using FinanceSystem.Application.Contracts.Payments.Command;
using FinanceSystem.Application.Contracts.Payments.Events;
using FinanceSystem.Application.Gateways;
using FinanceSystem.Application.Payments.CommandHandlers;
using FinanceSystem.Domain.LedgerEntries;
using FinanceSystem.Domain.LedgerEntries.Enums;
using FinanceSystem.Domain.AccountTypeRules;
using FinanceSystem.Domain.FinanceAccounts;
using FinanceSystem.Domain.FinanceAccounts.DomainServices;
using FinanceSystem.Domain.FinanceAccounts.Enums;
using FinanceSystem.Domain.Payments;
using FinanceSystem.Domain.Payments.Enums;
using FinanceSystem.Domain.Payments.Exceptions;
using FinanceSystem.Domain.PaymentServiceProviders.Enums;
using FinanceSystem.Domain.Tests.Unit.AccountTypeRuleUnitTests;
using FinanceSystem.Domain.Tests.Unit.PaymentUnitTests;
using FluentAssertions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Shared.Core;
using Shared.Core.Events;
using Shared.Domain;

namespace FinanceSystem.Application.Tests.Unit.PaymentUnitTest;

public class ProcessTopUpCallbackCommandHandlerTests
{
    private const long PaymentId = 42;
    private const long UserAccountId = 22;
    private const string Token = "token-123";
    private const string ReferenceNumber = "ref-1";
    private const string ResultPageUrl = "https://result.example/topup";

    private readonly IPaymentRepository _paymentRepository = Substitute.For<IPaymentRepository>();
    private readonly IFinanceAccountRepository _financeAccountRepository = Substitute.For<IFinanceAccountRepository>();
    private readonly IAccountTypeRuleRepository _accountTypeRuleRepository = Substitute.For<IAccountTypeRuleRepository>();
    private readonly ILedgerEntryRepository _ledgerEntryRepository = Substitute.For<ILedgerEntryRepository>();
    private readonly IPspGatewayFactory _pspGatewayFactory = Substitute.For<IPspGatewayFactory>();
    private readonly IPspGateway _pspGateway = Substitute.For<IPspGateway>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IEventPublisher _publisher = Substitute.For<IEventPublisher>();
    private readonly PspCallback _callback = MakeSuccessfulCallback();
    private readonly ProcessTopUpCallbackCommandHandler _handler;

    public ProcessTopUpCallbackCommandHandlerTests()
    {
        _pspGateway.Code.Returns(PspCode.Saman);
        _pspGateway.ParseCallbackAsync(Arg.Any<IReadOnlyDictionary<string, string>>(), Arg.Any<CancellationToken>()).Returns(_ => _callback);
        _pspGatewayFactory.Get(PspCode.Saman).Returns(_pspGateway);
        _accountTypeRuleRepository.GetTopUpRules(Arg.Any<CancellationToken>())
            .Returns(new List<AccountTypeRule> { new AccountTypeRuleBuilder().Build() });
        ArrangeUserAccount();

        _handler = new ProcessTopUpCallbackCommandHandler(
            _paymentRepository,
            new FinanceAccountEligibilityService(_financeAccountRepository, _accountTypeRuleRepository),
            _ledgerEntryRepository,
            _pspGatewayFactory,
            _unitOfWork,
            _publisher,
            Substitute.For<IEventListener>(),
            Options.Create(new PspOptions
            {
                Saman = new PspSettings { TopUpResultPageUrl = ResultPageUrl },
                BehPardakht = new PspSettings { TopUpResultPageUrl = ResultPageUrl }
            }));
    }

    [Fact]
    public async Task Handle_should_throw_when_payment_is_not_found()
    {
        Func<Task> act = () => _handler.Handle(MakeCommand());

        await act.Should().ThrowAsync<PaymentNotFoundException>();
        await _unitOfWork.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task Handle_should_throw_and_leave_payment_unchanged_when_psp_code_does_not_match()
    {
        var payment = await ArrangePaymentWithToken();
        var otherGateway = Substitute.For<IPspGateway>();
        otherGateway.Code.Returns(PspCode.BehPardakht);
        otherGateway.ParseCallbackAsync(Arg.Any<IReadOnlyDictionary<string, string>>(), Arg.Any<CancellationToken>()).Returns(_callback);
        _pspGatewayFactory.Get(PspCode.BehPardakht).Returns(otherGateway);
        var command = MakeCommand();
        command.PspCode = PspCode.BehPardakht;

        Func<Task> act = () => _handler.Handle(command);

        await act.Should().ThrowAsync<PspCodeMismatchException>();
        payment.State.Should().Be(PaymentState.TokenReceived);
    }

    [Fact]
    public async Task Handle_should_throw_and_leave_payment_unchanged_when_token_does_not_match()
    {
        var payment = await ArrangePaymentWithToken();
        _callback.Token = "forged-token";

        Func<Task> act = () => _handler.Handle(MakeCommand());

        await act.Should().ThrowAsync<CallbackTokenMismatchException>();
        payment.State.Should().Be(PaymentState.TokenReceived);
    }

    [Fact]
    public async Task Handle_should_report_success_without_verifying_again_when_payment_already_succeeded()
    {
        var payment = await ArrangePaymentWithToken();
        payment.StoreCallback(ReferenceNumber, new Money(PaymentBuilder.DefaultAmount), null, null, null);
        payment.MarkVerifying();
        await payment.MarkSucceeded(_publisher);

        await _handler.Handle(MakeCommand());

        payment.State.Should().Be(PaymentState.Succeeded);
        await _pspGateway.DidNotReceiveWithAnyArgs().VerifyPaymentAsync(default!, default);
        await AssertOutcome(TopUpOutcome.Success);
    }

    [Fact]
    public async Task Handle_should_throw_and_leave_payment_unchanged_when_state_is_not_token_received()
    {
        var payment = await ArrangePaymentWithToken();
        payment.StoreCallback(ReferenceNumber, new Money(PaymentBuilder.DefaultAmount - 1), "", "", "");
        await payment.MarkFailed(PaymentFailureReason.CallbackAmountMismatch, _publisher);

        Func<Task> act = () => _handler.Handle(MakeCommand());

        await act.Should().ThrowAsync<InvalidPaymentStateException>();
        payment.State.Should().Be(PaymentState.Failed);
        payment.FailureReason.Should().Be(PaymentFailureReason.CallbackAmountMismatch);
    }

    [Fact]
    public async Task Handle_should_store_callback_and_report_failure_without_verifying_when_callback_is_not_successful()
    {
        var payment = await ArrangePaymentWithToken();
        _callback.IsSuccess = false;
        _callback.ReferenceNumber = string.Empty;

        await _handler.Handle(MakeCommand());

        payment.State.Should().Be(PaymentState.Failed);
        await _pspGateway.DidNotReceiveWithAnyArgs().VerifyPaymentAsync(default!, default);
        await AssertOutcome(TopUpOutcome.Failure);
    }

    [Fact]
    public async Task Handle_should_mark_payment_failed_when_callback_amount_does_not_match()
    {
        var payment = await ArrangePaymentWithToken();
        _callback.Amount = new Money(PaymentBuilder.DefaultAmount - 1);

        await _handler.Handle(MakeCommand());

        payment.State.Should().Be(PaymentState.Failed);
        payment.FailureReason.Should().Be(PaymentFailureReason.CallbackAmountMismatch);
        await _pspGateway.DidNotReceiveWithAnyArgs().VerifyPaymentAsync(default!, default);
        await AssertOutcome(TopUpOutcome.Failure);
    }

    [Fact]
    public async Task Handle_should_throw_and_leave_payment_unchanged_when_reference_number_is_already_used()
    {
        var payment = await ArrangePaymentWithToken();
        var otherPayment = new PaymentBuilder().BuildTopUp();
        _paymentRepository.GetByReferenceNumberAsync(ReferenceNumber, Arg.Any<CancellationToken>()).Returns(otherPayment);

        Func<Task> act = () => _handler.Handle(MakeCommand());

        await act.Should().ThrowAsync<DuplicateReferenceNumberException>();
        payment.State.Should().Be(PaymentState.TokenReceived);
        payment.ReferenceNumber.Should().BeNull();
    }

    [Fact]
    public async Task Handle_should_save_verifying_state_before_sending_verify_request()
    {
        var payment = await ArrangePaymentWithToken();
        PaymentState? stateWhenSaved = null;
        _unitOfWork.When(u => u.SaveChangesAsync()).Do(_ => stateWhenSaved = payment.State);
        ArrangeVerification(new PaymentVerificationResponse { IsSuccess = false });

        await _handler.Handle(MakeCommand());

        stateWhenSaved.Should().Be(PaymentState.Verifying);
        Received.InOrder(() =>
        {
            _unitOfWork.SaveChangesAsync();
            _pspGateway.VerifyPaymentAsync(Arg.Any<PaymentVerificationRequest>(), Arg.Any<CancellationToken>());
        });
    }

    [Fact]
    public async Task Handle_should_mark_payment_failed_when_psp_rejects_verification()
    {
        var payment = await ArrangePaymentWithToken();
        ArrangeVerification(new PaymentVerificationResponse { IsSuccess = false });

        await _handler.Handle(MakeCommand());

        payment.State.Should().Be(PaymentState.Failed);
        payment.FailureReason.Should().Be(PaymentFailureReason.VerificationFailed);
        await AssertOutcome(TopUpOutcome.Failure);
    }

    [Fact]
    public async Task Handle_should_mark_payment_succeeded_and_credit_user_wallet_when_verification_succeeds()
    {
        var payment = await ArrangePaymentWithToken();
        var userAccount = ArrangeUserAccount();
        ArrangeVerification(VerifiedResponse(PaymentBuilder.DefaultAmount));

        await _handler.Handle(MakeCommand());

        payment.State.Should().Be(PaymentState.Succeeded);
        payment.SucceededAtUtc.Should().NotBeNull();
        payment.ReferenceNumber.Should().Be(ReferenceNumber);
        userAccount.CachedBalance.Should().Be(PaymentBuilder.DefaultAmount);
        await _ledgerEntryRepository.Received(1).AddAsync(Arg.Any<LedgerEntry>());
        await _ledgerEntryRepository.Received(1).AddAsync(Arg.Is<LedgerEntry>(e =>
            e.PaymentId == PaymentId &&
            e.FinanceAccountId == UserAccountId &&
            e.Amount.Value == PaymentBuilder.DefaultAmount &&
            e.Direction == EntryDirection.Inbound));
        await AssertOutcome(TopUpOutcome.Success);
    }

    private Payment ArrangePayment()
    {
        var payment = new PaymentBuilder()
            .WithPspCode(PspCode.Saman)
            .BuildTopUp();
        SetId(payment, PaymentId);

        _paymentRepository.GetByIdAsync(PaymentId, Arg.Any<CancellationToken>()).Returns(payment);

        return payment;
    }

    private async Task<Payment> ArrangePaymentWithToken()
    {
        var payment = ArrangePayment();
        payment.MarkTokenReceived(Token);
        return payment;
    }

    private FinanceAccount ArrangeUserAccount()
    {
        var userAccount = new FinanceAccount(
            FinanceAccountType.MainWallet, FinanceAccountState.Active, 1, new Money(0), DateTimeOffset.UtcNow, false);
        SetId(userAccount, UserAccountId);

        _financeAccountRepository.GetByUserIdAsync(PaymentBuilder.DefaultUserId, Arg.Any<CancellationToken>())
            .Returns(new List<FinanceAccount> { userAccount });

        return userAccount;
    }

    private void ArrangeVerification(PaymentVerificationResponse response)
    {
        _pspGateway.VerifyPaymentAsync(Arg.Any<PaymentVerificationRequest>(), Arg.Any<CancellationToken>()).Returns(response);
    }

    private static PaymentVerificationResponse VerifiedResponse(decimal amount)
    {
        return new PaymentVerificationResponse { IsSuccess = true, Amount = amount };
    }

    private static ProcessTopUpCallbackCommand MakeCommand()
    {
        return new ProcessTopUpCallbackCommand
        {
            PspCode = PspCode.Saman
        };
    }

    private static PspCallback MakeSuccessfulCallback()
    {
        return new PspCallback
        {
            ReservationNumber = PaymentId,
            IsSuccess = true,
            Token = Token,
            ReferenceNumber = ReferenceNumber,
            Amount = new Money(PaymentBuilder.DefaultAmount)
        };
    }

    private async Task AssertOutcome(TopUpOutcome outcome)
    {
        await _publisher.Received(1).Publish(Arg.Is<TopUpCallbackHandled>(e => e.Outcome == outcome && e.ResultPageUrl == ResultPageUrl));
    }

    private static void SetId<TKey>(EntityBase<TKey> entity, TKey id)
    {
        typeof(EntityBase<TKey>).GetProperty(nameof(EntityBase<TKey>.Id))!.SetValue(entity, id);
    }
}
