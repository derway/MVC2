using System.ComponentModel.DataAnnotations;

namespace App2.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "請輸入帳號")]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "請輸入密碼")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "請輸入驗證碼")]
    public string ValidateCode { get; set; } = string.Empty;
    public string Messsage { get; set; } = string.Empty ;
}
