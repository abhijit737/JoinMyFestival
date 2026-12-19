using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Infrastructure.Services.Payments;

public sealed class PaymentGatewayFactory(IEnumerable<IPaymentGateway> gateways) : IPaymentGatewayFactory
{
    public IPaymentGateway GetGateway(PaymentProvider provider)
        => gateways.FirstOrDefault(g => g.Provider == provider)
           ?? throw new BusinessRuleException($"Payment provider '{provider}' is not supported.");
}
