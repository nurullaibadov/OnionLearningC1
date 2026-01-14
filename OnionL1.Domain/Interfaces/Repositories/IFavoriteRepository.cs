using OnionL1.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionL1.Domain.Interfaces.Repositories
{
    public interface IFavoriteRepository : IGenericRepository<Favorite>
    {
        Task<IEnumerable<Favorite>> GetFavoritesByUserIdAsync(int userId);

        /// <summary>
        /// Kullanıcı bu mülkü favorilere eklemiş mi?
        /// </summary>
        Task<bool> IsFavoriteAsync(int userId, int propertyId);

        /// <summary>
        /// Kullanıcının favorilerindeki mülkleri getir (Property entity'leri)
        /// </summary>
        Task<IEnumerable<Property>> GetFavoritePropertiesByUserIdAsync(int userId);

        /// <summary>
        /// Favori ekle veya çıkar (toggle)
        /// </summary>
        Task<bool> ToggleFavoriteAsync(int userId, int propertyId);
    }
}
