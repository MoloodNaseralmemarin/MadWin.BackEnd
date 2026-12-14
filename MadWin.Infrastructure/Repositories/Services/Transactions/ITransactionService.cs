
using MadWin.Domain.Entities.Advices;
using MadWin.Domain.Entities.Transactions;

namespace MadWin.Infrastructure.Repositories.Services.Transactions
{
    public interface ITransactionService
    {
        Task AddTransaction(TransactionModel transaction);

        //Task AddAdvice(AdviceModel transaction);
    }
}
