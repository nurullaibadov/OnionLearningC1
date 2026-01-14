using OnionL1.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionL1.Domain.Interfaces.Repositories
{
    public interface IContactMessageRepository : IGenericRepository<ContactMessage>
    {
        Task<IEnumerable<ContactMessage>> GetUnreadMessagesAsync();

        /// <summary>
        /// Kullanıcıya ait mesajları getir
        /// </summary>
        Task<IEnumerable<ContactMessage>> GetMessagesByUserIdAsync(int userId);

        /// <summary>
        /// Mülke ait mesajları getir
        /// </summary>
        Task<IEnumerable<ContactMessage>> GetMessagesByPropertyIdAsync(int propertyId);

        /// <summary>
        /// Cevap verilmemiş mesajları getir
        /// </summary>
        Task<IEnumerable<ContactMessage>> GetUnrepliedMessagesAsync();

        /// <summary>
        /// Mesajı okundu olarak işaretle
        /// </summary>
        Task MarkAsReadAsync(int messageId);

        /// <summary>
        /// Mesaja cevap ver
        /// </summary>
        Task ReplyToMessageAsync(int messageId, string replyMessage, int repliedByUserId);
    }
}
