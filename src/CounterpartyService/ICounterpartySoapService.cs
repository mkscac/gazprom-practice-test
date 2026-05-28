using System.ServiceModel;
using CounterpartyService.Generated;
using Models.Counterparties;

namespace CounterpartyService;

[ServiceContract(Namespace = "test.counterparty")]
public interface ICounterpartySoapService
{
    [OperationContract(Action = "test.counterparty.ReceiveCounterparty")]
    CounterpartyResponseDto ReceiveCounterparty(ReceiveCounterpartyRequest request);
}
