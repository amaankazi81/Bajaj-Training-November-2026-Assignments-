using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PO.Models;

public abstract class Person 
{
    [Required(ErrorMessage = "Contact Name is Required!")]
    [MaxLength(100, ErrorMessage = "Contact Name can not be exceed 100 charachter")]
    public string ContactName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Contact Number is Required!")]
    [MaxLength(15, ErrorMessage = "Contact Number can not be exceed 100 charachter")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Email is Required!")]
    [MaxLength(100, ErrorMessage = "Email can not be exceed 100 charachter")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Address is Required!")]
    [MaxLength(300, ErrorMessage = "Address can not be exceed 300 charachter")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is Required!")]
    [MaxLength(100, ErrorMessage = "City can not be exceed 100 charachter")]
    public string City { get; set; } = string.Empty;
}
