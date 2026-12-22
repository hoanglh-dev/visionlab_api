
using BusinessObject.DTOs.PublicationType;
using BusinessObject.Models;

namespace BusinessObject.Services.PublicationTypeServices
{
    public interface IPublicationTypeServices
    {
        Task<ResultModel> GetAllPublicationTypes(int page = 1, int pageSize = 20);
        Task<ResultModel> GetPublicationTypeById(Guid id);
        Task<ResultModel> GetPublicationTypeByName(string typeName);
        Task<ResultModel> CreatePublicationType(PublicationTypeCreateDto typeDto);
        Task<ResultModel> UpdatePublicationType(Guid id, PublicationTypeDto typeDto);
        Task<ResultModel> DeletePublicationType(Guid id);
    }
}