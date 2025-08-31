using UserSheduler.Domain.Constants;
using UserSheduler.Domain.Models;

namespace UserSheduler.Domain.Validators
{
    public static class UserValidator
    {
        public static bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                name.Length >= ModelConstants.UserNameMinLength &&
                name.Length <= ModelConstants.UserNameMaxLength;
        }

        public static bool IsUserValid(User user)
        {
            return IsValidName(user.Name);
        }
    }
}
