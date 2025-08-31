using UserSheduler.Domain.Constants;
using UserSheduler.Domain.Models;

namespace UserSheduler.Domain.Validators;

public static class WorkValidator
{
    public static bool IsValidTitle(string title)
    {
        return !string.IsNullOrWhiteSpace(title) &&
               title.Length >= ModelConstants.WorkTitleMinLength &&
               title.Length <= ModelConstants.WorkTitleMaxLength;
    }

    public static bool IsWorkValid(Work work)
    {
        return IsValidTitle(work.Title);
    }
}
