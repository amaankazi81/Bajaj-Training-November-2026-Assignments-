using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class OrderDetailsService
{
    private readonly ICommonRepository<OrderDetail> _orderDetailRepository;

    public OrderDetailsService(ICommonRepository<OrderDetail> orderDetailRepository)
    {
        _orderDetailRepository = orderDetailRepository;
    }

    public async Task<List<OrderDetail>> GetAllOrderDetailsAsync()
    {
        return await _orderDetailRepository.GetAllAsync();
    }

    public async Task<OrderDetail> GetOrderDetailDetailsAsync(int orderDetailId)
    {
        return await _orderDetailRepository.GetDetailsAsync(orderDetailId);
    }

    public async Task<int> RegisterOrderDetail(OrderDetail orderDetail)
    {
        return await _orderDetailRepository.AddAsync(orderDetail);
    }

    public async Task<int> ModifyOrderDetail(OrderDetail orderDetail)
    {
        return await _orderDetailRepository.UpdateAsync(orderDetail);

    }
    public async Task<int> DeleteOrderDetail(int id)
    {
        return await _orderDetailRepository.DeleteAsync(id);
    }
}
