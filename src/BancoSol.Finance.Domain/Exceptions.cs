namespace BancoSol.Finance.Domain;

public sealed class DomainValidationException(string message) : Exception(message);
public sealed class NotFoundException(string message) : Exception(message);
public sealed class ExchangeRateUnavailableException(string message) : Exception(message);
