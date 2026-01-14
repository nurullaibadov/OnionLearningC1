using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionL1.Domain.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IPropertyRepository Properties { get; }

        /// <summary>
        /// PropertyImage repository
        /// </summary>
        IPropertyImageRepository PropertyImages { get; }

        /// <summary>
        /// Favorite repository
        /// </summary>
        IFavoriteRepository Favorites { get; }

        /// <summary>
        /// Payment repository
        /// </summary>
        IPaymentRepository Payments { get; }

        /// <summary>
        /// ContactMessage repository
        /// </summary>
        IContactMessageRepository ContactMessages { get; }

        // ========== TRANSACTION METHODS ==========

        /// <summary>
        /// Tüm değişiklikleri database'e kaydeder (Asenkron)
        /// </summary>
        /// <returns>Etkilenen satır sayısı</returns>
        Task<int> SaveChangesAsync();

        /// <summary>
        /// Transaction başlatır
        /// </summary>
        Task BeginTransactionAsync();

        /// <summary>
        /// Transaction'ı commit eder (onayla)
        /// </summary>
        Task CommitTransactionAsync();

        /// <summary>
        /// Transaction'ı rollback eder (geri al)
        /// </summary>
        Task RollbackTransactionAsync();
    }
}
