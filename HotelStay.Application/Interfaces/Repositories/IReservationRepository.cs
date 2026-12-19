using Application.Dtos;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IReservationRepository
{
    /// <summary>Выполняет действие в транзакции. Если действие вернуло false, транзакция откатывается.</summary>
    Task InTransactionAsync(Func<Task<bool>> action);

    /// <summary>SELECT ... FOR UPDATE на строку номера.</summary>
    Task LockRoomAsync(int roomId);

    /// <summary>SELECT ... FOR UPDATE на строку бронирования.</summary>
    Task LockReservationAsync(int reservationId);

    Task<int?> GetRoomIdAsync(int reservationId);
    Task<bool> ExistsAsync(int id);
    Task<bool> HasOverlapAsync(int roomId, DateTime checkIn, DateTime checkOut, int? excludeReservationId);

    Task AddAsync(Reservation reservation);
    Task<Reservation?> GetByIdAsync(int id);
    Task<Reservation?> GetByIdForUpdateAsync(int id);
    void RemoveServiceLine(ReservationService line);
    Task DeleteAsync(Reservation reservation);
    Task SaveChangesAsync();

    Task<(List<Reservation> Items, int TotalCount)> SearchAsync(ReservationFilterDto filter);
    Task<List<Reservation>> GetArrivalsAsync(DateTime date);
    Task<List<Reservation>> GetDeparturesAsync(DateTime date);
    Task<List<Reservation>> GetCurrentAsync();
    Task<List<Reservation>> GetByRoomAsync(int roomId, DateTime from, DateTime to);
    Task<List<Reservation>> GetByGuestAsync(int guestId);
    Task<List<Reservation>> GetCoveringAsync(DateTime date);
    Task<int> CountOccupiedRoomsAsync(DateTime date);
    Task<List<Reservation>> GetCheckedOutAsync(DateTime from, DateTime to);
    Task<List<Reservation>> GetCheckedOutByGuestAsync(int guestId);
    Task<List<DebtorDto>> GetDebtorsAsync();
    Task<List<Payment>> GetPaymentsAsync(int reservationId);
    Task<List<StatusHistory>> GetHistoryAsync(int reservationId);

    Task<bool> HasActiveForRoomAsync(int roomId);
    Task<bool> HasActiveWithGuestsAboveAsync(int roomTypeId, int capacity);
}
