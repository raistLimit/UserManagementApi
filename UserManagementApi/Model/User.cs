using System.ComponentModel.DataAnnotations;

public class User
{
    public int UserId { get; set; }

    [Required(ErrorMessage = "UserName is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "UserName must be between 3 and 100 characters.")]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "UserName can only contain letters, numbers, and underscores.")]
    required public string UserName { get; set; }
}
