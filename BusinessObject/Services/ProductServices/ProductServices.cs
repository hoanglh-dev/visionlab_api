using System;
using System.Linq;
using System.Threading.Tasks;
using BusinessObject.DTOs.Product;
using BusinessObject.Models;
using DataAccess.Models;
using DataAccess.Repository.ProductRepository;

namespace BusinessObject.Services.ProductServices
{
    public class ProductServices : IProductServices
    {
        private readonly IProductRepository _productRepository;

        public ProductServices(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ResultModel> GetAllProducts()
        {
            try
            {
                var products = await _productRepository.GetAll();
                var productDtos = products.Select(p => MapProductToDto(p)).ToList();

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Products retrieved successfully",
                    Data = productDtos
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

        public async Task<ResultModel> GetProductById(Guid id)
        {
            try
            {
                var product = await _productRepository.Get(id);
                if (product == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Product not found"
                    };
                }

                var productDto = MapProductToDto(product);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Product retrieved successfully",
                    Data = productDto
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

        public async Task<ResultModel> CreateProduct(ProductCreateDto productDto)
        {
            try
            {
                var product = new Product
                {
                    Title = productDto.Title,
                    ProductUrl = productDto.ProductUrl,
                    Description = productDto.Description,
                    CreatedAt = DateTime.Now
                };

                var productId = await _productRepository.Insert(product);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 201,
                    Message = "Product created successfully",
                    Data = productId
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

        public async Task<ResultModel> UpdateProduct(Guid id, ProductUpdateDto productDto)
        {
            try
            {
                var product = await _productRepository.Get(id);
                if (product == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Product not found"
                    };
                }

                product.Title = productDto.Title;
                product.ProductUrl = productDto.ProductUrl;
                product.Description = productDto.Description;

                await _productRepository.Update(product);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Product updated successfully"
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

        public async Task<ResultModel> DeleteProduct(Guid id)
        {
            try
            {
                var product = await _productRepository.Get(id);
                if (product == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Product not found"
                    };
                }

                await _productRepository.Remove(product);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Product deleted successfully"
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

        private ProductDto MapProductToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Title = product.Title,
                ProductUrl = product.ProductUrl,
                Description = product.Description,
                CreatedAt = product.CreatedAt
            };
        }
    }
}