using Fartak.Application.Framework.Queries;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.Files.Queries.GetFileContent
{
    // خواندن محتوای فایل پیوست برای سرو کردن با GET /api/files/{id}
    public sealed record GetFileContentQuery(
        long AttachmentId) : IQuery<Result<GetFileContentResult>>;

    public sealed record GetFileContentResult(
        byte[] Content,
        string ContentType);
}
