using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Framework;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.Files.Queries.GetFileContent
{
    public sealed class GetFileContentQueryHandler
        : IRequestHandler<GetFileContentQuery, Result<GetFileContentResult>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IFileStorage _fileStorage;

        public GetFileContentQueryHandler(
            IApplicationDbContext context,
            IFileStorage fileStorage)
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        public async Task<Result<GetFileContentResult>> Handle(GetFileContentQuery request, CancellationToken ct)
        {
            var attachment = await _context.Set<Fartak.Domain.Attachment.Attachment>().AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == Fartak.Domain.Attachment.AttachmentId.From(request.AttachmentId), ct);
            if (attachment is null)
                return Result.Failure<GetFileContentResult>(Error.Create(
                    "File.NotFound",
                    $"فایل با شناسه {request.AttachmentId} یافت نشد."));

            var readResult = await _fileStorage.ReadAsync(attachment.FilePath, ct);
            if (readResult.IsFailure)
                return Result.Failure<GetFileContentResult>(Error.Create(
                    "File.Missing",
                    "فایل فیزیکی یافت نشد — احتمالاً از استوریج حذف شده است."));

            return Result.Success(new GetFileContentResult(
                readResult.Value,
                attachment.MimeType ?? "application/octet-stream"));
        }
    }
}
