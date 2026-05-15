using System.ComponentModel.DataAnnotations;

namespace FeedOps.Api.Models;

public class AiAskRequest
{
    [Required(ErrorMessage = "Soru boş olamaz.")]
    [MaxLength(500, ErrorMessage = "Soru en fazla 500 karakter olabilir.")]
    public string Question { get; set; } = "";
}
