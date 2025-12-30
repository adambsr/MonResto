using API_2.Models;
using metiers.Models;
using Microsoft.EntityFrameworkCore;

namespace API_2.Repositories
{
    public class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
        public PaymentRepository(ApplicationContext context) : base(context) { }

        public async Task<Payment?> GetPaymentWithOrderAsync(int paymentId)
        {
            return await _dbSet
                .Include(p => p.Order)
                .FirstOrDefaultAsync(p => p.Id == paymentId);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByUserAsync(string userId)
        {
            return await _dbSet
                .Include(p => p.Order)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Payment?> GetPaymentByTransactionIdAsync(string transactionId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(p => p.TransactionId == transactionId);
        }
    }
}

