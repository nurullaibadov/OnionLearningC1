using OnionL1.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionL1.Domain.Interfaces.Repositories
{
    public interface IPropertyImageRepository : IGenericRepository<PropertyImage>
    {
        Task<IEnumerable<PropertyImage>> GetImagesByPropertyIdAsync(int propertyId);

        /// <summary>
        /// Mülkün kapak resmini getir
        /// </summary>
        Task<PropertyImage?> GetCoverImageByPropertyIdAsync(int propertyId);

        /// <summary>
        /// Mülke ait tüm resimleri sil
        /// </summary>
        Task DeleteImagesByPropertyIdAsync(int propertyId);
    }
}
