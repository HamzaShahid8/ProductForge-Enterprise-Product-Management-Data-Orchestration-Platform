using ProductAPI.DTOs;

namespace ProductAPI.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductReadDto>> GetAllAsync();

        Task<ProductReadDto?> GetByIdAsync(int id);

        Task<ProductReadDto> CreateAsync(ProductWriteDto dto);

        Task<ProductReadDto?> UpdateAsync(int id, ProductUpdateDto dto);

        Task<bool> DeleteAsync(int id);
    }
}