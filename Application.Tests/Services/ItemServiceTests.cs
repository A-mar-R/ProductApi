using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.DTOs.Items;
using Application.Interfaces;
using Application.Services;
using Application.Tests.Mapping;
using AutoMapper;
using Domain.Entities;
using Moq;
using Xunit;

namespace Application.Tests.Services;

public class ItemServiceTests
{
    private readonly Mock<IItemRepository> _repository;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly IMapper _mapper;

    public ItemServiceTests()
    {
        _repository = new Mock<IItemRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _mapper = AutoMapperFixture.CreateMapper();
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenItemDoesNotExist()
    {
        // Arrange
        _repository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Item?)null);

        var service = new ItemService(
            _repository.Object,
            _unitOfWork.Object,
            _mapper);

        // Act
        var result = await service.GetByIdAsync(1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnItem_WhenItemExists()
    {
        // Arrange
        var item = new Item
        {
            Id = 1,
            ProductId = 1,
            Quantity = 10
        };

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(item);

        var service = new ItemService(
            _repository.Object,
            _unitOfWork.Object,
            _mapper);

        // Act
        var result = await service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result!.Id);
        Assert.Equal(10, result.Quantity);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateItem()
    {
        // Arrange
        var request = new CreateItemRequest
        {
            ProductId = 1,
            Quantity = 5
        };

        var service = new ItemService(
            _repository.Object,
            _unitOfWork.Object,
            _mapper);

        // Act
        await service.CreateAsync(request);

        // Assert
        _repository.Verify(
            x => x.AddAsync(It.IsAny<Item>()),
            Times.Once);

        _unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenItemExists()
    {
        // Arrange
        var item = new Item
        {
            Id = 1,
            ProductId = 1,
            Quantity = 10
        };

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(item);

        var service = new ItemService(
            _repository.Object,
            _unitOfWork.Object,
            _mapper);

        // Act
        var result = await service.DeleteAsync(1);

        // Assert
        Assert.True(result);

        _repository.Verify(
            x => x.Delete(item),
            Times.Once);

        _unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}