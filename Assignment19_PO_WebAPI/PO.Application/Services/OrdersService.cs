using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class OrdersService
{
    private readonly ICommonRepository<Order> _orderRepository;

    public OrdersService(ICommonRepository<Order> orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<List<Order>> GetAllOrdersAsync()
    {
        return await _orderRepository.GetAllAsync();
    }

    public async Task<Order> GetOrderDetailsAsync(int orderId)
    {
        return await _orderRepository.GetDetailsAsync(orderId);
    }

    public async Task<int> RegisterOrder(Order order)
    {
        return await _orderRepository.AddAsync(order);
    }

    public async Task<int> ModifyOrder(Order order)
    {
        return await _orderRepository.UpdateAsync(order);
    }

    public async Task<int> DeleteOrder(int id)
    {
        return await _orderRepository.DeleteAsync(id);
    }
}
