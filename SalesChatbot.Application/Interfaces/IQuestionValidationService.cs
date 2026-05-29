namespace SalesChatbot.Application.Interfaces;

public interface IQuestionValidationService
{
    Task<(bool IsValid, string Message)> ValidateQuestionAsync(string question);
}
