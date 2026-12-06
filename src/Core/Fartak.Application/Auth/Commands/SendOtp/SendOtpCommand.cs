using Fartak.Domain.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fartak.Application.Auth.Commands.SendOtp
{
    public sealed record SendOtpCommand(string Phone) : IRequest<Result>;
}
