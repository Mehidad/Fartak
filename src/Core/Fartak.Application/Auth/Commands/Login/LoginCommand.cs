using Fartak.Application.Auth.DTO;
using Fartak.Domain.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fartak.Application.Auth.Commands.Login
{
    public sealed record LoginCommand(string Phone, string Code) : IRequest<Result<AuthResult>>;

}
