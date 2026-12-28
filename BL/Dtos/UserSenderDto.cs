using System;
using System.Collections.Generic;

namespace BL.Dtos;

public partial class UserSenderDto : BaseDto
{
    public Guid UserId { get; set; }

    public string SenderName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public Guid CityId { get; set; }
    public string PostalCode { get; set; }
    public bool IsDefault { get; set; }
    public string OtherAddress { get; set; } = null!;
    public string Contact { get; set; } = null!;
    public string Address { get; set; } = null!;
}
