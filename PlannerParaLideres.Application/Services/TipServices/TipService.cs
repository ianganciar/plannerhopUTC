using ClosedXML.Excel;
using CsvHelper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using PlannerParaLideres.Domain.Entities.Tips;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using PlannerParaLideres.Shared.DTOs.TipDtos;
using PlannerParaLideres.Shared.ResultPattern;
using System.Formats.Asn1;
using System.Globalization;
using System.Net;

namespace PlannerParaLideres.Application.Services.TipServices
{
    public class TipService : ITipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<TipInputModel> _tipValidator;

        public TipService(IUnitOfWork unitOfWork, IValidator<TipInputModel> tipValidator)
        {
            _unitOfWork = unitOfWork;
            _tipValidator = tipValidator;
        }

        public async Task<Result<List<TipViewModel>>> GetAllAsync(DateTime startDate, DateTime endDate, Shared.DTOs.TipDtos.TipTypeEnum tipType )
        {
            if (startDate > endDate)
            {
                return Result.Failure<List<TipViewModel>>(
                    "Start date cannot be later than end date",
                    HttpStatusCode.BadRequest);
            }

            var tips = await _unitOfWork.TipRepository.GetAllAsync(startDate, endDate,(Domain.Entities.Tips.TipTypeEnum)tipType);

            if (tips.Count == 0)
            {
                return Result.Failure<List<TipViewModel>>(
                    "No tips found",
                    HttpStatusCode.NotFound);
            }

            var response = tips.Select(t => new TipViewModel
            {
                Id = t.Id,
                Title = t.Title,
                TipType = (Shared.DTOs.TipDtos.TipTypeEnum)t.TipType,
                ReferenceDate = t.ReferenceDate
            }).ToList();

            return Result.Success(response);
        }

        public async Task<Result<TipViewModel>> GetByIdAsync(Guid id)
        {
            var tip = await _unitOfWork.TipRepository.GetByIdAsync(id);

            if (tip == null)
            {
                return Result.Failure<TipViewModel>(
                    "Tip not found",
                    HttpStatusCode.NotFound);
            }

            var response = new TipViewModel
            {
                Id = tip.Id,
                Title = tip.Title,
                TipType = (Shared.DTOs.TipDtos.TipTypeEnum)tip.TipType,
                ReferenceDate = tip.ReferenceDate
            };

            return Result.Success(response);
        }

        public async Task<Result<TipViewModel>> CreateAsync(TipInputModel model)
        {
            var validationResult = await _tipValidator.ValidateAsync(model);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result.Failure<TipViewModel>(
                    "Invalid input data",
                    HttpStatusCode.BadRequest,
                    errors);
            }

            // Verifica se já existe uma tip com o mesmo título e data
            var existingTip = await _unitOfWork.TipRepository.GetByTitleAndReferenceDateAsync(model.Title, model.ReferenceDate);
            if (existingTip != null)
            {
                return Result.Failure<TipViewModel>(
                    "A tip with the same title and reference date already exists.",
                    HttpStatusCode.BadRequest);
            }

            var newTip = new Tip
            {
                Title = model.Title,
                TipType = (Domain.Entities.Tips.TipTypeEnum)model.TipType,
                ReferenceDate = model.ReferenceDate
            };

            await _unitOfWork.TipRepository.AddAsync(newTip);
            await _unitOfWork.SaveChangesAsync();

            var createdTipViewModel = new TipViewModel
            {
                Id = newTip.Id,
                Title = newTip.Title,
                TipType = (Shared.DTOs.TipDtos.TipTypeEnum)newTip.TipType,
                ReferenceDate = newTip.ReferenceDate
            };

            return Result.Success(createdTipViewModel, HttpStatusCode.Created);
        }


        public async Task<Result> DeleteAsync(Guid id)
        {
            var deleted = await _unitOfWork.TipRepository.DeleteAsync(id);

            if (!deleted)
            {
                return Result.Failure(
                    "Tip not found",
                    HttpStatusCode.NotFound);
            }

            await _unitOfWork.SaveChangesAsync();
            return Result.Success("Tip deleted successfully");
        }

        public async Task<Result> UpdateAsync(Guid id, TipInputModel model)
        {
            var validationResult = await _tipValidator.ValidateAsync(model);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result.Failure(
                    "Invalid input data",
                    HttpStatusCode.BadRequest,
                    errors);
            }

            var existingTip = await _unitOfWork.TipRepository.GetByIdAsync(id);
            if (existingTip == null)
            {
                return Result.Failure(
                    "Tip not found",
                    HttpStatusCode.NotFound);
            }

            // Atualiza os dados da dica
            existingTip.Title = model.Title;
            existingTip.TipType = (Domain.Entities.Tips.TipTypeEnum)model.TipType;
            existingTip.ReferenceDate = model.ReferenceDate;

            await _unitOfWork.TipRepository.UpdateAsync(existingTip);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success("Tip updated successfully");
        }

        public async Task<Result> ProcessTipsFromFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Result.Failure("Nenhum arquivo enviado.", HttpStatusCode.BadRequest);

            var tipsToInsert = new List<Tip>();
            var duplicateMessages = new List<string>();
            var validationErrors = new List<string>();

            try
            {
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheets.First();

                var titleIndex = 1;
                var tipTypeIndex = 2;
                var referenceDateIndex = 3;

                for (int rowIndex = 2; rowIndex <= worksheet.LastRowUsed().RowNumber(); rowIndex++)
                {
                    var row = worksheet.Row(rowIndex);
                    var title = row.Cell(titleIndex).GetString();
                    var tipTypeStr = row.Cell(tipTypeIndex).GetString();
                    var referenceDateStr = row.Cell(referenceDateIndex).GetString();

                    if (string.IsNullOrWhiteSpace(title))
                    {
                        validationErrors.Add($"Linha {rowIndex}: Título é obrigatório.");
                        continue;
                    }

                    if (!Enum.TryParse<Domain.Entities.Tips.TipTypeEnum>(tipTypeStr, out var tipType))
                    {
                        validationErrors.Add($"Linha {rowIndex}: Tipo de dica inválido: {tipTypeStr}");
                        continue;
                    }

                    if (!DateTime.TryParseExact(referenceDateStr, new[] { "dd/MM/yyyy", "yyyy-MM-dd" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out var referenceDate))
                    {
                        validationErrors.Add($"Linha {rowIndex}: Data inválida ({referenceDateStr}). Use o formato dd/MM/yyyy.");
                        continue;
                    }

                    var model = new TipInputModel
                    {
                        Title = title,
                        TipType = (Shared.DTOs.TipDtos.TipTypeEnum)tipType,
                        ReferenceDate = referenceDate
                    };

                    var validationResult = await _tipValidator.ValidateAsync(model);
                    if (!validationResult.IsValid)
                    {
                        validationErrors.AddRange(validationResult.Errors.Select(e => $"Linha {rowIndex}: {e.ErrorMessage}"));
                        continue;
                    }

                    var duplicate = await _unitOfWork.TipRepository.GetByTitleAndReferenceDateAsync(model.Title, model.ReferenceDate);
                    if (duplicate != null)
                    {
                        duplicateMessages.Add($"Linha {rowIndex}: Dica '{model.Title}' com data {model.ReferenceDate:dd/MM/yyyy} já existe.");
                        continue;
                    }

                    tipsToInsert.Add(new Tip
                    {
                        Title = model.Title,
                        TipType = (Domain.Entities.Tips.TipTypeEnum)model.TipType,
                        ReferenceDate = model.ReferenceDate
                    });
                }

                if (validationErrors.Any())
                    return Result.Failure("Algumas dicas não passaram na validação", HttpStatusCode.BadRequest, validationErrors);

                if (tipsToInsert.Any())
                {
                    await _unitOfWork.TipRepository.AddBulkAsync(tipsToInsert);
                    await _unitOfWork.SaveChangesAsync();
                }

                var message = tipsToInsert.Any()
                    ? "Dicas importadas com sucesso."
                    : "Nenhuma dica nova foi importada.";

                if (duplicateMessages.Any())
                    message += " Duplicatas ignoradas: " + string.Join(" | ", duplicateMessages);

                return Result.Success(message, HttpStatusCode.Created);
            }
            catch (Exception ex)
            {
                return Result.Failure($"Erro ao processar o arquivo Excel: {ex.Message}", HttpStatusCode.InternalServerError);
            }
        }

        public Task<byte[]> GenerateExcelTemplateAsync()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("TemplateDicas");

            worksheet.Cell(1, 1).Value = "Título";
            worksheet.Cell(1, 2).Value = "Tipo da Dica (Daily, Weekly, Monthly, MonthlyBook)";
            worksheet.Cell(1, 3).Value = "Data de Referência (dd/MM/yyyy)";

            // Linha de exemplo
            worksheet.Cell(2, 1).Value = "Leia o capítulo 1 do livro X";
            worksheet.Cell(2, 2).Value = "MonthlyBook";
            worksheet.Cell(2, 3).Value = DateTime.Today.ToString("dd/MM/yyyy");

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return Task.FromResult(stream.ToArray());
        }



    }
}
