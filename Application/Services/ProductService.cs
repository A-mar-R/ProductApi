//using Microsoft.Extensions.Logging;
using Application.DTOs.Products;
using Application.Interfaces;
using Application.Pagination;
using AutoMapper;
using Domain.Entities;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    //private readonly ILogger<ProductService> _logger;
    public ProductService(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
        //ILogger<ProductService> logger)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        //_logger = logger;
    }

    public async Task<PagedResponse<ProductResponse>> GetAllAsync(
     PaginationRequest paginationRequest)
    {
        var products = await _productRepository.GetAllAsync(paginationRequest);

        return new PagedResponse<ProductResponse>
        {
            Data = _mapper.Map<IReadOnlyList<ProductResponse>>(products.Data),

            PageNumber = products.PageNumber,

            PageSize = products.PageSize,

            TotalRecords = products.TotalRecords,

            TotalPages = products.TotalPages
        };
    }

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        //_logger.LogInformation(  "Fetching product with Id {Id}.", id);
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
        {
            //_logger.LogWarning( "Product with Id {Id} was not found.", id);
            return null;
        }
        //_logger.LogInformation("Product with Id {Id} found.", id);
        return _mapper.Map<ProductResponse>(product);
    }

    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request)
    {
        //_logger.LogInformation( "Creating product {ProductName}.", request.ProductName);
        var product = _mapper.Map<Product>(request);

        product.CreatedOn = DateTime.UtcNow;

        await _productRepository.AddAsync(product);

        await _unitOfWork.SaveChangesAsync();

        //_logger.LogInformation("Product {ProductName} created successfully.", request.ProductName);

        return _mapper.Map<ProductResponse>(product);
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateProductRequest request)
    {
        //_logger.LogInformation( "Updating product {Id}.",  id);
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
        {
            //_logger.LogWarning( "Update failed. Product {Id} not found.", id);
            return false;
        }

        _mapper.Map(request, product);

        product.ModifiedOn = DateTime.UtcNow;

        _productRepository.Update(product);

        await _unitOfWork.SaveChangesAsync();
        //_logger.LogInformation( "Product {Id} updated successfully.", id);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        //_logger.LogInformation(   "Deleting product {Id}.", id);
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
        {
            //_logger.LogWarning("Delete failed. Product {Id} not found.", id);
            return false;
        }

        _productRepository.Delete(product);

        await _unitOfWork.SaveChangesAsync();
        //_logger.LogInformation( "Product {Id} deleted successfully.",  id);
        return true;
    }
}