using OnionL1.Domain.Entities;
using OnionL1.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionL1.Domain.Interfaces.Repositories
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<IEnumerable<Payment>> GetPaymentsByUserIdAsync(int userId);

        /// <summary>
        /// Mülke ait ödemeleri getir
        /// </summary>
        Task<IEnumerable<Payment>> GetPaymentsByPropertyIdAsync(int propertyId);

        /// <summary>
        /// Duruma göre ödemeleri getir
        /// </summary>
        Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(PaymentStatus status);

        /// <summary>
        /// Transaction ID'ye göre ödeme getir
        /// </summary>
        Task<Payment?> GetPaymentByTransactionIdAsync(string transactionId);

        /// <summary>
        /// Kullanıcının toplam ödeme tutarını getir
        /// </summary>
        Task<decimal> GetTotalPaymentsByUserIdAsync(int userId);

        /// <summary>
        /// Tarih aralığında ödemeleri getir
        /// </summary>
        Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(
            DateTime startDate,
            DateTime endDate);
    }
}
