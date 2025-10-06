using Microsoft.AspNetCore.Mvc.RazorPages;
using SimpleCalculator.Models;

namespace SimpleCalculator.Pages;

public class IndexModel : PageModel
{
    private readonly Calculator _calculator = new();

    public string Result { get; private set; } = "0";
    public string Error { get; private set; } = string.Empty;

    public void OnPost(string num1, string num2, string operation)
    {
        if (double.TryParse(num1, out double a) && double.TryParse(num2, out double b))
        {
            try
            {
                double res = operation switch
                {
                    "+" => _calculator.Add(a, b),
                    "-" => _calculator.Subtract(a, b),
                    "*" => _calculator.Multiply(a, b),
                    "/" => _calculator.Divide(a, b),
                    _ => 0
                };
                Result = res.ToString("F2");  // Formater til 2 desimaler
                Error = string.Empty;
            }
            catch (InvalidOperationException ex)
            {
                Error = ex.Message;
                Result = "Feil";
            }
        }
        else
        {
            Error = "Ugyldige tall!";
            Result = "0";
        }
    }
}