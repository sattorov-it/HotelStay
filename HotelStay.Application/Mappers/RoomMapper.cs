using Application.Dtos;
using Domain.Entities;

namespace Application.Mappers;

public static class RoomMapper
{
    public static RoomDto ToDto(Room room) => new()
    {
        Id = room.Id,
        RoomNumber = room.RoomNumber,
        RoomTypeId = room.RoomTypeId,
        RoomTypeName = room.RoomType.Name,
        Floor = room.Floor,
        BasePrice = room.RoomType.BasePrice,
        Capacity = room.RoomType.Capacity,
        IsActive = room.IsActive,
        NeedsCleaning = room.NeedsCleaning
    };

    public static RoomTypeDto ToDto(RoomType type) => new()
    {
        Id = type.Id,
        Name = type.Name,
        Description = type.Description,
        BasePrice = type.BasePrice,
        Capacity = type.Capacity
    };
}
