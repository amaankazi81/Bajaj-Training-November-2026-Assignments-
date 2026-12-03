using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public abstract class Person : BaseEntity
{
    [Required(ErrorMessage = "Contact Name is Required!")]
    [MaxLength(100, ErrorMessage = "Contact Name can not be exceed 100 charachter")]
    public string ContactName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is Required!")]
    [MaxLength(300, ErrorMessage = "Address can not be exceed 300 charachter")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is Required!")]
    [MaxLength(100, ErrorMessage = "City can not be exceed 100 charachter")]
    public string City { get; set; } = string.Empty;
}
