using Application.Dtos;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IReservationService
{
    Task<ApiResponse<string>> CreateReservationAsync(CreateReservationDto request);
    Task<ApiResponse<ReservationDto>> GetByIdAsync(int id);
    Task<ApiResponse<string>> UpdateReservationStatusAsync(int id, UpdateReservationStatusDto request);
    Task<ApiResponse<string>> AddServiceAsync(int id, AddReservationServiceDto request);
    Task<ApiResponse<OccupancyDto>> GetOccupancyAsync(DateTime date);
    Task<ApiResponse<RevenueDto>> GetRevenueAsync(DateTime from, DateTime to);
    Task<ApiResponse<PagedResultDto<ReservationDto>>> SearchAsync(ReservationFilterDto filter);
    Task<ApiResponse<List<ReservationDto>>> GetArrivalsAsync(DateTime date);
    Task<ApiResponse<List<ReservationDto>>> GetDeparturesAsync(DateTime date);
    Task<ApiResponse<InvoiceDto>> GetInvoiceAsync(int id);
    Task<ApiResponse<string>> ChangeDatesAsync(int id, ChangeReservationDatesDto request);
    Task<ApiResponse<string>> ChangeRoomAsync(int id, ChangeReservationRoomDto request);
    Task<ApiResponse<string>> RemoveServiceAsync(int id, int reservationServiceId);
    Task<ApiResponse<string>> DeleteAsync(int id);
    Task<ApiResponse<PriceCalculationDto>> CalculateAsync(CalculatePriceDto request);
    Task<ApiResponse<List<ReservationDto>>> GetCurrentAsync();
    Task<ApiResponse<string>> UpdateServiceQuantityAsync(int id, int reservationServiceId, UpdateServiceQuantityDto request);
    Task<ApiResponse<List<RoomTypeRevenueDto>>> GetRevenueByRoomTypeAsync(DateTime from, DateTime to);
    Task<ApiResponse<string>> MarkNoShowAsync(int id);
    Task<ApiResponse<string>> AddPaymentAsync(int id, AddPaymentDto request);
    Task<ApiResponse<List<PaymentDto>>> GetPaymentsAsync(int id);
    Task<ApiResponse<List<DebtorDto>>> GetDebtorsAsync();
    Task<ApiResponse<List<StatusHistoryDto>>> GetHistoryAsync(int id);
}
