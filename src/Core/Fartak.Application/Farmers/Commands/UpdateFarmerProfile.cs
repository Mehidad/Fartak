using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.Farmers.Commands
{
    public sealed record UpdateFarmerProfileCommand(
         long FarmerId,
         string? FullName,
         string? NationalId,
         long? RegionId,
         string? Village,
         string? Address) : IRequest<Result>;
}
