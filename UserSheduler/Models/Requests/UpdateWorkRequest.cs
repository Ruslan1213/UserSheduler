using System.ComponentModel.DataAnnotations;
using UserSheduler.Attributes;
using UserSheduler.Domain.Constants;
using UserSheduler.Domain.Enums;

namespace UserSheduler.Models.Requests;

public class UpdateWorkRequest
{
    public int Id { get; set; }

    [Required]
    [MaxLength(ModelConstants.WorkTitleMaxLength)]
    public string Title { get; set; } = null!;


    [EnumValidation(typeof(WorkPriority))]
    public WorkPriority Priority { get; set; }
}
