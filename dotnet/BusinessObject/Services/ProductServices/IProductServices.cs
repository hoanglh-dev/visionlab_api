
using BusinessObject.DTOs.Product;
using BusinessObject.Models;

namespace BusinessObject.Services.ProductServices
{
    public interface IProductServices
    {
        Task<ResultModel> GetAllProducts();
        Task<ResultModel> GetProductById(string idOrSlug);
        Task<ResultModel> CreateProduct(ProductCreateDto productDto);
        Task<ResultModel> UpdateProduct(Guid id, ProductUpdateDto productDto);
        Task<ResultModel> DeleteProduct(Guid id);
    }
}