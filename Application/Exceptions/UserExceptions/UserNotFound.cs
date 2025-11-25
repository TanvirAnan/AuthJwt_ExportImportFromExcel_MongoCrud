using BuildingBlocks.Exceptions;

namespace Application.Exceptions.UserExceptions;



public class UserNotFoundException : NotFoundException
{
    public UserNotFoundException(Guid Id) : base("Product", Id)
    {
    }
}
