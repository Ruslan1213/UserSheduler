using System.ComponentModel.DataAnnotations;
using UserSheduler.Attributes;
using UserSheduler.Domain.Constants;
using UserSheduler.Domain.Enums;

namespace UserSheduler.Models.Requests;

public class CreateWorkRequest
{
    [Required]
    [MaxLength(ModelConstants.WorkTitleMaxLength)]
    public string Title { get; set; } = null!;

    [EnumValidation(typeof(WorkPriority))]
    public WorkPriority WorkPriority { get; set; }
}
