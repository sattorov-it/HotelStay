using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class UpdateServiceQuantityDto
{
    [Range(1, 1000)]
    public int Quantity { get; set; }
}
