using PO.Application.Contracts;
using PO.Entities;

namespace PO.Application.Services;

public class OrderDetailService
{
    private readonly ICommonRepository<OrderDetail> _orderDetailRepository;

    public OrderDetailService(ICommonRepository<OrderDetail> orderDetailRepository)
    {
        _orderDetailRepository = orderDetailRepository;
    }

    public async Task<List<OrderDetail>> GetAllOrderDetailAsync()
    {
        return await _orderDetailRepository.GetAllAsync();
    }

    public async Task<OrderDetail> GetOrderDetailDetailsAsync(int orderDetailId)
    {
        return await _orderDetailRepository.GetDetailsAsync(orderDetailId);
    }

    public async Task<int> RegisterOrderDetail(OrderDetail orderDetail)
    {
        await _orderDetailRepository.InsertAsync(orderDetail);
        return await _orderDetailRepository.SaveChangeAsync();
    }

    public async Task<int> ModifyOrderDetail(OrderDetail orderDetail)
    {
        await _orderDetailRepository.UpdateAsync(orderDetail);
        return await _orderDetailRepository.SaveChangeAsync();
    }

    public async Task<int> DeleteOrderDetail(OrderDetail orderDetail)
    {
        await _orderDetailRepository.DeleteAsync(orderDetail);
        return await _orderDetailRepository.SaveChangeAsync();
    }
}
