
using BusinessObject.DTOs.PublicationType;
using BusinessObject.Models;

using DataAccess.Models;
using DataAccess.Repositories.PublicationTypeRepository;
using BusinessObject.Helpers;

namespace BusinessObject.Services.PublicationTypeServices
{
    public class PublicationTypeServices : IPublicationTypeServices
    {
        private readonly IPublicationTypeRepository _publicationTypeRepository;

        public PublicationTypeServices(IPublicationTypeRepository publicationTypeRepository)
        {
            _publicationTypeRepository = publicationTypeRepository;
        }

        public async Task<ResultModel> CreatePublicationType(PublicationTypeCreateDto typeDto)
        {
            var existingType = await _publicationTypeRepository.GetPublicationTypeByName(typeDto.TypeName);
            if (existingType != null)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = "A publication type with this name already exists"
                };
            }

            var publicationType = new PublicationType
            {
                TypeName = typeDto.TypeName,
                Description = typeDto.Description,
                CreatedAt = DateTime.Now
            };

            await _publicationTypeRepository.Insert(publicationType);

            return new ResultModel
            {
                IsSuccess = true,
                Code = 201,
                Message = "Publication type created successfully",
                Data = publicationType.Id
            };
        }

        public async Task<ResultModel> DeletePublicationType(Guid id)
        {
            var publicationType = await _publicationTypeRepository.Get(id);
            if (publicationType == null)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 404,
                    Message = "Publication type not found"
                };
            }

            // Check if there are any publications using this type
            if (publicationType.Publications.Any())
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = "Cannot delete publication type as it is being used by existing publications"
                };
            }

            await _publicationTypeRepository.Remove(publicationType);

            return new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Message = "Publication type deleted successfully"
            };
        }

        public async Task<ResultModel> GetAllPublicationTypes(int page = 1, int pageSize = 20)
        {
            var (currentPage, size, skip, take) = PageQuery.Normalize(page, pageSize);
            var (types, total) = await _publicationTypeRepository.GetPaged(skip, take);
            var typeDtos = types.Select(t => new PublicationTypeDto
            {
                Id = t.Id,
                TypeName = t.TypeName,
                Description = t.Description,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            }).ToList();

            return new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Message = "Publication types retrieved successfully",
                Data = new PagedResult<PublicationTypeDto> { Items = typeDtos, Page = currentPage, PageSize = size, Total = total }
            };
        }

        public async Task<ResultModel> GetPublicationTypeById(Guid id)
        {
            var type = await _publicationTypeRepository.Get(id);
            if (type == null)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 404,
                    Message = "Publication type not found"
                };
            }

            var typeDto = new PublicationTypeDto
            {
                Id = type.Id,
                TypeName = type.TypeName,
                Description = type.Description,
                CreatedAt = type.CreatedAt,
                UpdatedAt = type.UpdatedAt
            };

            return new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Message = "Publication type retrieved successfully",
                Data = typeDto
            };
        }

        public async Task<ResultModel> GetPublicationTypeByName(string typeName)
        {
            var type = await _publicationTypeRepository.GetPublicationTypeByName(typeName);
            if (type == null)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 404,
                    Message = "Publication type not found"
                };
            }

            var typeDto = new PublicationTypeDto
            {
                Id = type.Id,
                TypeName = type.TypeName,
                Description = type.Description,
                CreatedAt = type.CreatedAt,
                UpdatedAt = type.UpdatedAt
            };

            return new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Message = "Publication type retrieved successfully",
                Data = typeDto
            };
        }

        public async Task<ResultModel> UpdatePublicationType(Guid id, PublicationTypeDto typeDto)
        {
            var publicationType = await _publicationTypeRepository.Get(id);
            if (publicationType == null)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 404,
                    Message = "Publication type not found"
                };
            }

            // Check if name is being changed and if a type with the new name already exists
            if (publicationType.TypeName != typeDto.TypeName)
            {
                var existingType = await _publicationTypeRepository.GetPublicationTypeByName(typeDto.TypeName);
                if (existingType != null && existingType.Id != id)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = "A publication type with this name already exists"
                    };
                }
            }

            publicationType.TypeName = typeDto.TypeName;
            publicationType.Description = typeDto.Description;
            publicationType.UpdatedAt = DateTime.Now;

            await _publicationTypeRepository.Update(publicationType);

            return new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Message = "Publication type updated successfully"
            };
        }
    }
}