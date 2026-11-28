using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Case;
using Fartak.Domain.Framework;
using Fartak.Domain.HarvestRecord.Events;
using Fartak.Domain.User;

namespace Fartak.Domain.HarvestRecord
{
    // رکورد برداشت (جدول harvest_records) — وزن‌کشی محصول در مرکز جمع‌آوری (PHASE-2)؛
    // سه وزن ثبت می‌شود: خام (gross)، تار (tare) و نال (net).
    //
    // invariant دامنه: وزن نال = وزن خام − وزن تار. وقتی خام و تار هر دو ثبت شوند،
    // نال بلافاصله در دامنه بازمحاسبه می‌شود؛ اگر هر سه با هم ارسال شوند، همخوانی کنترل
    // می‌شود (NetMismatch) — تریگر DB فقط پشتیبان است. اگر مرکز فقط وزن نال بدهد،
    // ثبت مستقیم نال مجاز است (بدون خام/تار).
    //
    // طبق قاعده timestamp/is_active: UpdatedAt نگه می‌شود (created_at دارد)؛
    // is_active نداریم → Activate/Deactivate ندارد؛ وضعیت نداریم → رکورد وزن‌کشی اصلاح‌پذیر است
    // تا پیش از شروع فروش (کنترل نهایی در Application).
    // وزن‌ها numeric(12,2) و رطوبت numeric(5,2) هستند.
    public sealed class HarvestRecord : AggregateRoot<HarvestRecordId>
    {
        public const int MaxCenterTitleLength = 150;    // varchar(150)
        public const int MaxGradeTitleLength = 60;      // varchar(60)
        public const int MaxNoteLength = 2000;          // note از نوع text
        public const int WeightScale = 2;               // numeric(12,2)
        public const int MoistureScale = 2;             // numeric(5,2)
        public const decimal MaxMoisturePct = 100m;

        public CaseId CaseId { get; private set; }                  // پروندهٔ صاحب برداشت
        public DateTime WeighedAt { get; private set; }             // زمان وزن‌کشی
        public string? CenterTitle { get; private set; }            // مرکز جمع‌آوری
        public decimal? GrossKg { get; private set; }               // وزن خام (کیلوگرم)
        public decimal? TareKg { get; private set; }                // وزن تار — تارِ بسته/سایه‌وزن (کیلوگرم)
        public decimal? NetKg { get; private set; }                 // وزن نال = خام − تار (کیلوگرم)
        public decimal? MoisturePct { get; private set; }           // درصد رطوبت (۰ تا ۱۰۰)
        public string? GradeTitle { get; private set; }             // درجهٔ کیفی نهایی وزن‌کشی
        public UserId? RecordedBy { get; private set; }             // وزن‌کش
        public string? Note { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private HarvestRecord() { } // برای EF Core

        private HarvestRecord(
            HarvestRecordId id,
            CaseId caseId,
            DateTime weighedAt,
            string? centerTitle,
            decimal? grossKg,
            decimal? tareKg,
            decimal? netKg,
            decimal? moisturePct,
            string? gradeTitle,
            UserId? recordedBy,
            string? note)
            : base(id)
        {
            CaseId = caseId;
            WeighedAt = weighedAt;
            CenterTitle = centerTitle;
            GrossKg = grossKg;
            TareKg = tareKg;
            NetKg = netKg;
            MoisturePct = moisturePct;
            GradeTitle = gradeTitle;
            RecordedBy = recordedBy;
            Note = note;
            CreatedAt = DateTime.UtcNow;
        }

        public static Result<HarvestRecord> Create(
            HarvestRecordId id,
            CaseId caseId,
            DateTime weighedAtUtc,
            UserId? recordedBy = null,
            string? centerTitle = null,
            decimal? grossKg = null,
            decimal? tareKg = null,
            decimal? netKg = null,
            decimal? moisturePct = null,
            string? gradeTitle = null,
            string? note = null)
        {
            if (id is null)
                return Result.Failure<HarvestRecord>(HarvestRecordErrors.NullReference);

            if (caseId == CaseId.Empty)
                return Result.Failure<HarvestRecord>(HarvestRecordErrors.CaseNotSpecified);

            if (weighedAtUtc > DateTime.UtcNow)
                return Result.Failure<HarvestRecord>(HarvestRecordErrors.WeighedAtInFuture);

            var weightsResult = ValidateWeights(grossKg, tareKg, netKg);
            if (weightsResult.IsFailure)
                return Result.Failure<HarvestRecord>(weightsResult.Error);

            var moistureResult = ValidateMoisture(moisturePct);
            if (moistureResult.IsFailure)
                return Result.Failure<HarvestRecord>(moistureResult.Error);

            var normalizedCenterTitle = centerTitle?.Trim();
            if (normalizedCenterTitle is not null && normalizedCenterTitle.Length > MaxCenterTitleLength)
                return Result.Failure<HarvestRecord>(HarvestRecordErrors.CenterTitleTooLong(normalizedCenterTitle.Length));

            var normalizedGradeTitle = gradeTitle?.Trim();
            if (normalizedGradeTitle is not null && normalizedGradeTitle.Length > MaxGradeTitleLength)
                return Result.Failure<HarvestRecord>(HarvestRecordErrors.GradeTitleTooLong(normalizedGradeTitle.Length));

            var trimmedNote = note?.Trim();
            if (trimmedNote is not null && trimmedNote.Length > MaxNoteLength)
                return Result.Failure<HarvestRecord>(HarvestRecordErrors.NoteTooLong);

            var resolvedNetKg = ResolveNetKg(grossKg, tareKg, netKg);

            var record = new HarvestRecord(
                id, caseId, weighedAtUtc, normalizedCenterTitle,
                grossKg, tareKg, resolvedNetKg, moisturePct,
                normalizedGradeTitle, recordedBy, trimmedNote);

            record.AddDomainEvent(new HarvestRecordCreatedEvent(
                id.Value,
                caseId.Value,
                weighedAtUtc,
                normalizedCenterTitle,
                grossKg,
                tareKg,
                resolvedNetKg,
                moisturePct,
                normalizedGradeTitle,
                recordedBy?.Value,
                trimmedNote));

            return Result.Success(record);
        }

        // اصلاح وزن‌ها — نال همیشه بازمحاسبه یا کنترل می‌شود
        public Result SetWeights(decimal? grossKg, decimal? tareKg, decimal? netKg = null)
        {
            var weightsResult = ValidateWeights(grossKg, tareKg, netKg);
            if (weightsResult.IsFailure)
                return weightsResult;

            var resolvedNetKg = ResolveNetKg(grossKg, tareKg, netKg);
            if (grossKg == GrossKg && tareKg == TareKg && resolvedNetKg == NetKg)
                return Result.Failure(HarvestRecordErrors.WeightsUnchanged);

            var oldGrossKg = GrossKg;
            var oldTareKg = TareKg;
            var oldNetKg = NetKg;
            GrossKg = grossKg;
            TareKg = tareKg;
            NetKg = resolvedNetKg;

            AddDomainEvent(new HarvestRecordWeightsSetEvent(
                Id.Value,
                CaseId.Value,
                oldGrossKg,
                oldTareKg,
                oldNetKg,
                GrossKg,
                TareKg,
                NetKg));

            return Result.Success();
        }

        // درصد رطوبت — بین ۰ تا ۱۰۰؛ با null قابل پاک‌سازی است
        public Result SetMoisture(decimal? moisturePct)
        {
            var moistureResult = ValidateMoisture(moisturePct);
            if (moistureResult.IsFailure)
                return moistureResult;

            if (moisturePct == MoisturePct)
                return Result.Success();

            var oldMoisturePct = MoisturePct;
            MoisturePct = moisturePct;

            AddDomainEvent(new HarvestRecordMoistureSetEvent(
                Id.Value,
                CaseId.Value,
                oldMoisturePct,
                moisturePct));

            return Result.Success();
        }

        // درجهٔ کیفی نهایی وزن‌کشی — با null قابل پاک‌سازی است
        public Result SetGrade(string? gradeTitle)
        {
            var normalizedGradeTitle = gradeTitle?.Trim();
            if (normalizedGradeTitle is not null && normalizedGradeTitle.Length > MaxGradeTitleLength)
                return Result.Failure(HarvestRecordErrors.GradeTitleTooLong(normalizedGradeTitle.Length));

            if (normalizedGradeTitle == GradeTitle)
                return Result.Failure(HarvestRecordErrors.GradeUnchanged);

            var oldGradeTitle = GradeTitle;
            GradeTitle = normalizedGradeTitle;

            AddDomainEvent(new HarvestRecordGradeSetEvent(
                Id.Value,
                CaseId.Value,
                oldGradeTitle,
                normalizedGradeTitle));

            return Result.Success();
        }

        // مرکز جمع‌آوری — با null قابل پاک‌سازی است
        public Result SetCenter(string? centerTitle)
        {
            var normalizedCenterTitle = centerTitle?.Trim();
            if (normalizedCenterTitle is not null && normalizedCenterTitle.Length > MaxCenterTitleLength)
                return Result.Failure(HarvestRecordErrors.CenterTitleTooLong(normalizedCenterTitle.Length));

            if (normalizedCenterTitle == CenterTitle)
                return Result.Failure(HarvestRecordErrors.CenterUnchanged);

            var oldCenterTitle = CenterTitle;
            CenterTitle = normalizedCenterTitle;

            AddDomainEvent(new HarvestRecordCenterSetEvent(
                Id.Value,
                CaseId.Value,
                oldCenterTitle,
                normalizedCenterTitle));

            return Result.Success();
        }

        public Result SetNote(string? note)
        {
            var trimmedNote = note?.Trim();
            if (trimmedNote is not null && trimmedNote.Length > MaxNoteLength)
                return Result.Failure(HarvestRecordErrors.NoteTooLong);

            var oldNote = Note;
            Note = trimmedNote;

            AddDomainEvent(new HarvestRecordNoteChangedEvent(
                Id.Value,
                CaseId.Value,
                oldNote,
                trimmedNote));

            return Result.Success();
        }

        private static Result ValidateWeights(decimal? grossKg, decimal? tareKg, decimal? netKg)
        {
            if (grossKg is not null && grossKg.Value < 0)
                return Result.Failure(HarvestRecordErrors.InvalidWeight);

            if (tareKg is not null && tareKg.Value < 0)
                return Result.Failure(HarvestRecordErrors.InvalidWeight);

            if (netKg is not null && netKg.Value < 0)
                return Result.Failure(HarvestRecordErrors.InvalidWeight);

            if (grossKg is not null && tareKg is not null && tareKg.Value > grossKg.Value)
                return Result.Failure(HarvestRecordErrors.NetLessThanTare);

            // هر سه با هم ارسال شده‌اند → همخوانی نال با تفاضل کنترل می‌شود
            if (grossKg is not null && tareKg is not null && netKg is not null
                && netKg.Value != grossKg.Value - tareKg.Value)
                return Result.Failure(HarvestRecordErrors.NetMismatch);

            return Result.Success();
        }

        private static Result ValidateMoisture(decimal? moisturePct)
        {
            if (moisturePct is not null && (moisturePct.Value < 0 || moisturePct.Value > MaxMoisturePct))
                return Result.Failure(HarvestRecordErrors.InvalidMoisture);

            return Result.Success();
        }

        // اگر خام و تار هر دو هست، نال در دامنه بازمحاسبه می‌شود؛
        // وگرنه نال ارسالی (یا هیچ) ثبت می‌گردد
        private static decimal? ResolveNetKg(decimal? grossKg, decimal? tareKg, decimal? netKg)
            => grossKg is not null && tareKg is not null
                ? grossKg.Value - tareKg.Value
                : netKg;
    }
}
