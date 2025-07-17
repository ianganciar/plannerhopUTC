using ClosedXML.Excel;
using CsvHelper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using PlannerParaLideres.Domain.Entities.CheckLists;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
using PlannerParaLideres.Shared.ResultPattern;
using System.Globalization;
using System.Net;

namespace PlannerParaLideres.Application.Services.LeaderMonthCheckList;
public class LeaderMonthlyChecklistTemplateService : ILeaderMonthlyChecklistTemplateService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateChecklistTemplateInputModel> _validator;

    public LeaderMonthlyChecklistTemplateService(IUnitOfWork unitOfWork, IValidator<CreateChecklistTemplateInputModel> validator)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<Result<List<LeaderMonthlyChecklistTemplateViewModel>>> GetTemplatesForMonthAsync(DateTime checklistMonth)
    {
        var templates = await _unitOfWork.LeaderMonthlyChecklistTemplateRepository.GetTemplatesForMonthAsync(checklistMonth);

        var response = templates.Select(t => new LeaderMonthlyChecklistTemplateViewModel
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            ChecklistMonth = t.ChecklistMonth
        }).ToList();

        return Result.Success(response);
    }

    public async Task<Result> UpdateTemplateAsync(Guid id, UpdateChecklistItemInputModel model)
    {
        var existing = await _unitOfWork.LeaderMonthlyChecklistTemplateRepository.GetTemplateByIdAsync(id);
        if (existing is null)
            return Result.Failure("Template não encontrado.", HttpStatusCode.NotFound);

        existing.Title = model.Title;

        await _unitOfWork.LeaderMonthlyChecklistTemplateRepository.UpdateTemplateAsync(existing);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Template atualizado com sucesso.");
    }


    public async Task<Result> CreateTemplateAsync(CreateChecklistTemplateInputModel model)
    {
        
        var validationResult = await _validator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result.Failure("Dados inválidos.", HttpStatusCode.BadRequest, errors);
        }

        var template = new LeaderMonthlyChecklistTemplate
        {
            Title = model.Title,
            Description = model.Description,
            ChecklistMonth = model.ChecklistMonth ?? DateTime.UtcNow
        };

        await _unitOfWork.LeaderMonthlyChecklistTemplateRepository.AddTemplateAsync(template);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Checklist criado com sucesso.", HttpStatusCode.Created);
    }


    public async Task<Result> DeleteTemplateAsync(Guid templateId)
    {
        var template = await _unitOfWork.LeaderMonthlyChecklistTemplateRepository.GetTemplateByIdAsync(templateId);

        if (template == null)
        {
            return Result.Failure("Checklist não encontrado.", HttpStatusCode.NotFound);
        }

        await _unitOfWork.LeaderMonthlyChecklistTemplateRepository.DeleteTemplateAsync(template.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Checklist removido com sucesso.");
    }

    public async Task<Result> ProcessTemplatesFromFileAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return Result.Failure("Nenhum arquivo enviado.", HttpStatusCode.BadRequest);

        var templatesToInsert = new List<LeaderMonthlyChecklistTemplate>();
        var duplicateMessages = new List<string>();
        var validationErrors = new List<string>();

        try
        {
            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.First();

            // Verifica cabeçalhos esperados
            var headerRow = worksheet.Row(1);
            var titleIndex = 1;
            var checklistMonthIndex = 2;

            for (int rowIndex = 2; rowIndex <= worksheet.LastRowUsed().RowNumber(); rowIndex++)
            {
                var row = worksheet.Row(rowIndex);

                var title = row.Cell(titleIndex).GetString(); 
                
                var dateStr = row.Cell(checklistMonthIndex).GetString();

                if (string.IsNullOrWhiteSpace(title))
                {
                    validationErrors.Add($"Linha {rowIndex}: Título é obrigatório.");
                    continue;
                }

                if (!DateTime.TryParseExact(dateStr, new[] { "dd/MM/yyyy", "MM/yyyy", "yyyy-MM-dd" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var checklistMonth))
                {
                    validationErrors.Add($"Linha {rowIndex}: Data inválida ({dateStr}). Use formato dd/MM/yyyy.");
                    continue;
                }

                var model = new CreateChecklistTemplateInputModel
                {
                    Title = title,
                    ChecklistMonth = checklistMonth
                };

                var validationResult = await _validator.ValidateAsync(model);
                if (!validationResult.IsValid)
                {
                    validationErrors.AddRange(validationResult.Errors.Select(e => $"Linha {rowIndex}: {e.ErrorMessage}"));
                    continue;
                }

                var existingTemplates = await _unitOfWork.LeaderMonthlyChecklistTemplateRepository
                    .GetTemplatesForMonthAsync(checklistMonth);

                if (existingTemplates.Any(t => t.Title.Equals(title, StringComparison.OrdinalIgnoreCase)))
                {
                    duplicateMessages.Add($"Linha {rowIndex}: Template '{title}' para o mês {checklistMonth:MM/yyyy} já existe.");
                    continue;
                }

                templatesToInsert.Add(new LeaderMonthlyChecklistTemplate
                {
                    Title = title,
                    ChecklistMonth = checklistMonth
                });
            }

            if (validationErrors.Any())
            {
                return Result.Failure("Alguns templates não passaram na validação", HttpStatusCode.BadRequest, validationErrors);
            }

            if (templatesToInsert.Any())
            {
                await _unitOfWork.LeaderMonthlyChecklistTemplateRepository.AddTemplatesBulkAsync(templatesToInsert);
                await _unitOfWork.SaveChangesAsync();
            }

            var message = templatesToInsert.Any()
                ? "Templates importados com sucesso."
                : "Nenhum template novo foi importado.";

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
        var worksheet = workbook.Worksheets.Add("TemplateChecklist");

        // Cabeçalhos
        worksheet.Cell(1, 1).Value = "Título";
        worksheet.Cell(1, 2).Value = "Mês do Checklist (dd/MM/yyyy)";

        // Exemplo opcional
        worksheet.Cell(2, 1).Value = "Agendar feedback com os liderados";
        worksheet.Cell(2, 2).Value = DateTime.Today.ToString("dd/MM/yyyy");

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return Task.FromResult(stream.ToArray());
    }

}