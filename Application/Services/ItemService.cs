using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Items;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;

namespace Application.Services;

public class ItemService : IItemService
{
    private readonly IItemRepository _itemRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ItemService(
        IItemRepository itemRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _itemRepository = itemRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<ItemResponse>> GetAllAsync()
    {
        var items = await _itemRepository.GetAllAsync();

        return _mapper.Map<List<ItemResponse>>(items);
    }

    public async Task<ItemResponse?> GetByIdAsync(int id)
    {
        var item = await _itemRepository.GetByIdAsync(id);

        if (item == null)
        {
            return null;
        }

        return _mapper.Map<ItemResponse>(item);
    }

    public async Task<ItemResponse> CreateAsync(CreateItemRequest request)
    {
        var item = _mapper.Map<Item>(request);

        await _itemRepository.AddAsync(item);

        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ItemResponse>(item);
    }

    public async Task<bool> UpdateAsync(int id, UpdateItemRequest request)
    {
        var item = await _itemRepository.GetByIdAsync(id);

        if (item == null)
        {
            return false;
        }

        _mapper.Map(request, item);

        _itemRepository.Update(item);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _itemRepository.GetByIdAsync(id);

        if (item == null)
        {
            return false;
        }

        _itemRepository.Delete(item);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
