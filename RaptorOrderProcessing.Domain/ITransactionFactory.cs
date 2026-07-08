using System.Data;

namespace RaptorOrderProcessing.Domain;

public interface ITransactionFactory
{
    IDbTransaction CreateTransaction();
}
