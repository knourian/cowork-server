namespace CoWork.Framework.AspNetCore.Models;

public class ErrorModel
{
    public ErrorModel()
    {
    }

    public ErrorModel(string errorMessage)
    {
        ErrorMessage = errorMessage;
    }

    public string ErrorMessage { get; set; }
}