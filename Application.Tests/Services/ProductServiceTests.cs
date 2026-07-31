using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces;
using Application.Services;
using Application.Tests.Mapping;
using AutoMapper;
using Moq;

namespace Application.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repository;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly IMapper _mapper;

    public ProductServiceTests()
    {
        _repository = new Mock<IProductRepository>();

        _unitOfWork = new Mock<IUnitOfWork>();

        _mapper = AutoMapperFixture.CreateMapper();
    }
    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenProductDoesNotExist()
    {
        _repository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Domain.Entities.Product?)null);

        var service = new ProductService(
            _repository.Object,
            _unitOfWork.Object,
            _mapper);

        var result = await service.GetByIdAsync(1);

        Assert.Null(result);
    }
    [Fact]
    public async Task GetByIdAsync_ShouldReturnProduct_WhenProductExists()
    {
        var product = new Domain.Entities.Product
        {
            Id = 1,
            ProductName = "Laptop",
            CreatedBy = "Admin",
            CreatedOn = DateTime.UtcNow
        };

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(product);

        var service = new ProductService(
            _repository.Object,
            _unitOfWork.Object,
            _mapper);

        var result = await service.GetByIdAsync(1);

        Assert.NotNull(result);

        Assert.Equal(1, result!.Id);

        Assert.Equal("Laptop", result.ProductName);
    }
    [Fact]
    public async Task CreateAsync_ShouldSaveProduct()
    {
        var request = new Application.DTOs.Products.CreateProductRequest
        {
            ProductName = "Keyboard",
            CreatedBy = "Admin"
        };

        var service = new ProductService(
            _repository.Object,
            _unitOfWork.Object,
            _mapper);

        await service.CreateAsync(request);

        _repository.Verify(
            x => x.AddAsync(It.IsAny<Domain.Entities.Product>()),
            Times.Once);

        _unitOfWork.Verify(
    x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
    Times.Once);
    }
    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenProductExists()
    {
        var product = new Domain.Entities.Product
        {
            Id = 1
        };

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(product);

        var service = new ProductService(
            _repository.Object,
            _unitOfWork.Object,
            _mapper);

        var result = await service.DeleteAsync(1);

        Assert.True(result);

        _repository.Verify(x => x.Delete(product), Times.Once);

        _unitOfWork.Verify(
      x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
      Times.Once);
    }
}