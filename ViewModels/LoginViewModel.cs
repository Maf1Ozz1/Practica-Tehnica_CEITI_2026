using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScoalaApp.Services;

namespace ScoalaApp.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly DatabaseService _db = new();

    [ObservableProperty] private string  username     = "";
    [ObservableProperty] private string  password     = "";
    [ObservableProperty] private string  errorMessage = "";
    [ObservableProperty] private bool    hasError     = false;
    [ObservableProperty] private bool    isLoading    = false;

    public event Action<string, string>? LoginSuccess;

    [RelayCommand]
    private async Task LoginAsync()
    {
        HasError  = false;
        IsLoading = true;

        try
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Completeaza toate campurile.";
                HasError     = true;
                return;
            }

            // Hash parola cu SHA-256 (sau BCrypt in productie)
            var hash   = ComputeSha256(Password);
            var result = await _db.LoginAsync(Username.Trim(), hash);

            if (result is null || result.Succes == 0)
            {
                ErrorMessage = result?.Mesaj ?? "Eroare de autentificare.";
                HasError     = true;
                return;
            }

            LoginSuccess?.Invoke(Username.Trim(), result.Rol ?? "Profesor");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Eroare conexiune DB: {ex.Message}";
            HasError     = true;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private static string ComputeSha256(string raw)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
        var hash  = sha.ComputeHash(bytes);
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
    }
}
