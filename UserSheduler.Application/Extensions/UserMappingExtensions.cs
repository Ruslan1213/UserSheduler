using UserSheduler.Application.Models.Commands;
using UserSheduler.Domain.Models;

namespace UserSheduler.Application.Extensions;

public static class UserMappingExtensions
{
    public static User ToDomainModel(this CreateUserCommand command)
    {
        return new User
        {
            Name = command.Name,
        };
    }
    public static CreateUserDto ToCreatedDto(this User user)
    {
        return new CreateUserDto(user.Id);
    }

    public static UserDto ToDto(this User user)
    {
        return new UserDto(user.Id, user.Name);
    }

    public static User UpdateUserFromCommand(this UpdateUserCommand command, User userToUpdate)
    {
        userToUpdate.Id = command.Id;
        userToUpdate.Name = command.Name;

        return userToUpdate;
    }

    public static UpdateUserCommand ToUpdateCommand(this User user)
    {
        return new UpdateUserCommand(user.Id, user.Name);
    }
}
