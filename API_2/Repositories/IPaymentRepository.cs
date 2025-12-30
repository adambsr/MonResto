using metiers.Models;

namespace API_2.Repositories
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<Payment?> GetPaymentWithOrderAsync(int paymentId);
        Task<IEnumerable<Payment>> GetPaymentsByUserAsync(string userId);
        Task<Payment?> GetPaymentByTransactionIdAsync(string transactionId);
    }
}

