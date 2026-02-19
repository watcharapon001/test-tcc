using Domain.Common;

namespace Domain.Entities;

public class Product : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string QrCode => Code;
}
