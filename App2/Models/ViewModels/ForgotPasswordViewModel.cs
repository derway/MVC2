using System.ComponentModel.DataAnnotations;

namespace App2.Models.ViewModels;

public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "帳號必填")]
    public string UserId { get; set; } = string.Empty;


    [Required(ErrorMessage = "電子信箱必填")]
    [EmailAddress(ErrorMessage = "電子信箱格式錯誤")]
    public string Email { get; set; } = string.Empty;

}
