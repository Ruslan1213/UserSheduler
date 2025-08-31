using System.ComponentModel.DataAnnotations;
using UserSheduler.Domain.Constants;

namespace UserSheduler.Models.Requests;

public class UpdateUserRequest
{
    public int Id { get; set; }

    [Required]
    [MaxLength(ModelConstants.UserNameMaxLength)]
    public string Name { get; set; } = null!;
}
