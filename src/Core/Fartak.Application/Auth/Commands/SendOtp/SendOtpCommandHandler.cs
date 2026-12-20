using Fartak.Application.Contract;
using Fartak.Domain.Common;
using Fartak.Domain.Framework;
using Fartak.Domain.User;
using Fartak.Domain.User.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fartak.Application.Auth.Commands.SendOtp
{
    public sealed class SendOtpCommandHandler : IRequestHandler<SendOtpCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISmsOtpSender _smsOtpSender;
        private readonly IIdGenerator<long> _idGenerator;

        public SendOtpCommandHandler(
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            ISmsOtpSender smsOtpSender,
            IIdGenerator<long> idGenerator)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _smsOtpSender = smsOtpSender;
            _idGenerator = idGenerator;
        }

        public async Task<Result> Handle(SendOtpCommand request, CancellationToken ct)
        {
            try
            {
 // ۱. نرمال‌سازی شماره — VO خودش ۰۹ و ۹۸ و +۹۸ را به «98...» یکدست می‌کند
            var phoneResult = Phone.Create(request.Phone);
            if (phoneResult.IsFailure)
                return Result.Failure(phoneResult.Error);

            // ۲. کاربر موجود یا جدید؟ (ثبت‌نام = همین‌جا)
            var user = await _userRepository.GetByPhoneAsync(phoneResult.Value, ct);
            if (user is null)
            {
                var createResult = User.Create(UserId.From(_idGenerator.GetId()), phoneResult.Value);
                if (createResult.IsFailure)
                    return Result.Failure(createResult.Error);

                user = createResult.Value;
                    var roleResult = user.AssignRole((long)UserRole.Farmer);
                    if (roleResult.IsFailure)
                        return Result.Failure(roleResult.Error);
                    await _userRepository.AddAsync(user, ct);
            }

            // ۳. کد ۶ رقمی با انقضای ۲ دقیقه — منطقش داخل خود OTP.Generate است
            user.SetOtp(OTP.Generate());

            await _unitOfWork.SaveChangesAsync(ct);

            // ۴. ارسال — در محیط توسعه فقط لاگ می‌شود
            await _smsOtpSender.SendOtpAsync(phoneResult.Value.Value, user.OtpCode!.Code, ct);

            return Result.Success();
            }
            catch (Exception ex)
            {

                throw;
            }
           
        }
    }
}
