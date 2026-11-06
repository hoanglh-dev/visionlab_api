using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BusinessObject.DTOs.NewsCategory;
using BusinessObject.Models;
using DataAccess.Models;
using DataAccess.Repository.NewsCategoryRepository;

namespace BusinessObject.Services.NewsCategoryServices
{
    public class NewsCategoryServices : INewsCategoryServices
    {
        private readonly INewsCategoryRepository _newsCategoryRepository;

        public NewsCategoryServices(INewsCategoryRepository newsCategoryRepository)
        {
            _newsCategoryRepository = newsCategoryRepository;
        }

        public async Task<ResultModel> CreateCategory(NewsCategoryCreateDto categoryDto)
        {
            try
            {
                // Kiểm tra trùng lặp slug
                var existingCategoryBySlug = await _newsCategoryRepository.GetCategoryBySlug(categoryDto.Slug);
                if (existingCategoryBySlug != null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = "A category with this slug already exists"
                    };
                }
                
                // Kiểm tra trùng lặp tên
                var existingCategoryByName = await _newsCategoryRepository.GetCategoryByName(categoryDto.Name);
                if (existingCategoryByName != null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = "A category with this name already exists"
                    };
                }

                var category = new NewsCategory
                {
                    Name = categoryDto.Name,
                    Slug = categoryDto.Slug,
                    Description = categoryDto.Description,
                    CreatedAt = DateTime.Now
                };

                await _newsCategoryRepository.Insert(category);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 201,
                    Message = "Category created successfully",
                    Data = category.Id
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> DeleteCategory(Guid id)
        {
            try
            {
                var category = await _newsCategoryRepository.Get(id);
                if (category == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Category not found"
                    };
                }

                // Kiểm tra nếu danh mục đang được sử dụng bởi tin tức
                if (category.News.Any())
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = "Cannot delete category as it is being used by existing news"
                    };
                }

                await _newsCategoryRepository.Remove(category);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Category deleted successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> GetAllCategories()
        {
            try
            {
                var categories = await _newsCategoryRepository.GetAllCategories();
                var categoryDtos = categories.Select(c => MapCategoryToDto(c)).ToList();

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Categories retrieved successfully",
                    Data = categoryDtos
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> GetCategoryById(Guid id)
        {
            try
            {
                var category = await _newsCategoryRepository.Get(id);
                if (category == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Category not found"
                    };
                }

                var categoryDto = MapCategoryToDto(category);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Category retrieved successfully",
                    Data = categoryDto
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> GetCategoryByName(string name)
        {
            try
            {
                var category = await _newsCategoryRepository.GetCategoryByName(name);
                if (category == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Category not found"
                    };
                }

                var categoryDto = MapCategoryToDto(category);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Category retrieved successfully",
                    Data = categoryDto
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> GetCategoryBySlug(string slug)
        {
            try
            {
                var category = await _newsCategoryRepository.GetCategoryBySlug(slug);
                if (category == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Category not found"
                    };
                }

                var categoryDto = MapCategoryToDto(category);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Category retrieved successfully",
                    Data = categoryDto
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> UpdateCategory(Guid id, NewsCategoryUpdateDto categoryDto)
        {
            try
            {
                var category = await _newsCategoryRepository.Get(id);
                if (category == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Category not found"
                    };
                }

                // Kiểm tra trùng lặp slug nếu slug thay đổi
                if (category.Slug != categoryDto.Slug)
                {
                    var existingCategoryBySlug = await _newsCategoryRepository.GetCategoryBySlug(categoryDto.Slug);
                    if (existingCategoryBySlug != null && existingCategoryBySlug.Id != id)
                    {
                        return new ResultModel
                        {
                            IsSuccess = false,
                            Code = 400,
                            Message = "A category with this slug already exists"
                        };
                    }
                }
                
                // Kiểm tra trùng lặp tên nếu tên thay đổi
                if (category.Name != categoryDto.Name)
                {
                    var existingCategoryByName = await _newsCategoryRepository.GetCategoryByName(categoryDto.Name);
                    if (existingCategoryByName != null && existingCategoryByName.Id != id)
                    {
                        return new ResultModel
                        {
                            IsSuccess = false,
                            Code = 400,
                            Message = "A category with this name already exists"
                        };
                    }
                }

                category.Name = categoryDto.Name;
                category.Slug = categoryDto.Slug;
                category.Description = categoryDto.Description;
                category.UpdatedAt = DateTime.Now;

                await _newsCategoryRepository.Update(category);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Category updated successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        private NewsCategoryDto MapCategoryToDto(NewsCategory category)
        {
            return new NewsCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
        }
    }
} 