using PO.Application.Contracts;
using PO.Entities;

namespace PO.Application.Services;

public class OrderService
{
    private readonly ICommonRepository<Order> _orderRepository;

    public OrderService(ICommonRepository<Order> orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<List<Order>> GetAllOrderAsync()
    {
        return await _orderRepository.GetAllAsync();
    }

    public async Task<Order> GetOrderDetailsAsync(int orderId)
    {
        return await _orderRepository.GetDetailsAsync(orderId);
    }

    public async Task<int> RegisterOrder(Order order)
    {
        await _orderRepository.InsertAsync(order);
        return await _orderRepository.SaveChangeAsync();
    }

    public async Task<int> ModifyOrder(Order order)
    {
        await _orderRepository.UpdateAsync(order);
        return await _orderRepository.SaveChangeAsync();
    }

    public async Task<int> DeleteOrder(Order order)
    {
        await _orderRepository.DeleteAsync(order);
        return await _orderRepository.SaveChangeAsync();
    }
}
