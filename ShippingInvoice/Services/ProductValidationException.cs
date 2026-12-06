namespace ShippingInvoice.Services;

public sealed class GeneralValidationException(string message) : Exception(message)
{
}
