using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.Users.Commands.AssignRole
{
    public sealed record AssignRoleCommand(long UserId, long RoleId) : IRequest<Result>;
}
