using System.ComponentModel.DataAnnotations;

namespace mvc_forms_b_20260120.Models;

public class ContactFormModel
{
   public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Message { get; set; }
}
