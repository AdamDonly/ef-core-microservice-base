using Shared.Kernel;

namespace Users.Application.Common;

public sealed record UsersErrors
{
    public readonly static Error EmailTaken = new (
        "User already exists with that email.", 
        default, 
        nameof(EmailTaken));
}