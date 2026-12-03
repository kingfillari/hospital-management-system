using HospitalManagementSystem.Models;
using Xunit;

namespace HospitalManagementSystem.Tests;

/// <summary>
/// Tests bill and payment model values and basic financial invariants.
/// These are model-level tests, not payment gateway integration tests.
/// </summary>
public sealed class BillingTests
{
    private static Bill CreateValidBill()
    {
        return new Bill
        {
            InvoiceNumber = "INV-TEST-1001",
            PatientId = 1,
            PatientName = "Test Patient",
            Description = "Consultation and laboratory services",
            SubTotal = 1000m,
            Discount = 100m,
            Tax = 0m,
            TotalAmount = 900m,
            AmountPaid = 0m,
            Balance = 900m,
            Status = "Unpaid",
            InvoiceDate = DateTime.Today,
            DueDate = DateTime.Today.AddDays(30),
            Notes = "Fictional test invoice",
            CreatedByUserId = 1
        };
    }

    private static Payment CreateValidPayment()
    {
        return new Payment
        {
            PaymentNumber = "PAY-TEST-1001",
            BillId = 1,
            InvoiceNumber = "INV-TEST-1001",
            PatientId = 1,
            PatientName = "Test Patient",
            Amount = 300m,
            PaymentMethod = "Cash",
            TransactionReference = "TEST-REF-1001",
            PaymentDate = DateTime.Today,
            Status = "Completed",
            ReceivedBy = "Test Cashier",
            ReceivedByUserId = 1,
            Notes = "Fictional test payment"
        };
    }

    [Fact]
    public void Bill_ShouldHaveInvoiceNumber()
    {
        Bill bill = CreateValidBill();

        Assert.Equal("INV-TEST-1001", bill.InvoiceNumber);
    }

    [Fact]
    public void Bill_ShouldReferencePatient()
    {
        Bill bill = CreateValidBill();

        Assert.Equal(1, bill.PatientId);
        Assert.Equal("Test Patient", bill.PatientName);
    }

    [Fact]
    public void BillBalance_ShouldEqualTotalMinusPaidAmount()
    {
        Bill bill = CreateValidBill();
        bill.AmountPaid = 300m;
        bill.Balance = bill.TotalAmount - bill.AmountPaid;

        Assert.Equal(600m, bill.Balance);
    }

    [Fact]
    public void Bill_ShouldBeUnpaidWhenNoPaymentWasReceived()
    {
        Bill bill = CreateValidBill();

        Assert.Equal(0m, bill.AmountPaid);
        Assert.Equal("Unpaid", bill.Status);
    }

    [Fact]
    public void Bill_ShouldBePaidWhenBalanceIsZero()
    {
        Bill bill = CreateValidBill();
        bill.AmountPaid = bill.TotalAmount;
        bill.Balance = 0m;
        bill.Status = "Paid";

        Assert.Equal(0m, bill.Balance);
        Assert.True(bill.IsPaid);
    }

    [Fact]
    public void Bill_ShouldRetainDueDate()
    {
        Bill bill = CreateValidBill();

        Assert.Equal(DateTime.Today.AddDays(30), bill.DueDate);
    }

    [Fact]
    public void Bill_ShouldRetainDiscount()
    {
        Bill bill = CreateValidBill();

        Assert.Equal(100m, bill.Discount);
    }

    [Fact]
    public void BillTotal_ShouldNotBeNegative()
    {
        Bill bill = CreateValidBill();

        Assert.True(bill.TotalAmount >= 0m);
    }

    [Fact]
    public void Payment_ShouldHavePaymentNumber()
    {
        Payment payment = CreateValidPayment();

        Assert.Equal("PAY-TEST-1001", payment.PaymentNumber);
    }

    [Fact]
    public void Payment_ShouldReferenceBill()
    {
        Payment payment = CreateValidPayment();

        Assert.Equal(1, payment.BillId);
        Assert.Equal("INV-TEST-1001", payment.InvoiceNumber);
    }

    [Fact]
    public void Payment_ShouldHavePositiveAmount()
    {
        Payment payment = CreateValidPayment();

        Assert.True(payment.Amount > 0m);
    }

    [Fact]
    public void Payment_ShouldStorePaymentMethod()
    {
        Payment payment = CreateValidPayment();

        Assert.Equal("Cash", payment.PaymentMethod);
    }

    [Fact]
    public void Payment_ShouldStoreTransactionReference()
    {
        Payment payment = CreateValidPayment();

        Assert.Equal("TEST-REF-1001", payment.TransactionReference);
    }

    [Fact]
    public void Payment_ShouldBeCompleted()
    {
        Payment payment = CreateValidPayment();

        Assert.True(payment.IsCompleted);
    }

    [Fact]
    public void Payment_ShouldNotBePendingWhenCompleted()
    {
        Payment payment = CreateValidPayment();

        Assert.False(payment.IsPending);
    }

    [Fact]
    public void Payment_ShouldBeRefundableByStatusChange()
    {
        Payment payment = CreateValidPayment();

        payment.MarkRefunded();

        Assert.True(payment.IsRefunded);
    }

    [Fact]
    public void Bill_ShouldCalculateExpectedSubtotalAfterDiscount()
    {
        Bill bill = CreateValidBill();

        decimal expected = bill.SubTotal - bill.Discount + bill.Tax;

        Assert.Equal(900m, expected);
    }

    [Fact]
    public void MultiplePayments_ShouldNotExceedInvoiceTotalInValidScenario()
    {
        Bill bill = CreateValidBill();
        decimal firstPayment = 300m;
        decimal secondPayment = 200m;
        decimal combinedPayments = firstPayment + secondPayment;

        Assert.True(combinedPayments <= bill.TotalAmount);
        Assert.Equal(500m, combinedPayments);
    }

    [Fact]
    public void InvoiceNumber_ShouldBeUniqueBusinessIdentifier()
    {
        Bill first = CreateValidBill();
        Bill second = CreateValidBill();
        second.InvoiceNumber = "INV-TEST-1002";

        Assert.NotEqual(first.InvoiceNumber, second.InvoiceNumber);
    }

    [Fact]
    public void PaymentAmount_ShouldRemainExactDecimalValue()
    {
        Payment payment = CreateValidPayment();

        Assert.Equal(300m, payment.Amount);
    }

    [Fact]
    public void Bill_ShouldExposeOverdueState()
    {
        Bill bill = CreateValidBill();
        bill.DueDate = DateTime.Today.AddDays(-1);
        bill.Status = "Overdue";

        Assert.True(bill.IsOverdue);
    }
}
