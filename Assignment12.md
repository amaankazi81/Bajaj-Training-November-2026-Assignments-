**Data Annotations in C# .NET :** 
In C# .NET, Data Annotations serve as attributes to enforce validation rules and provide extra metadata for properties and classes. They are frequently utilized in various .NET projects, including ASP.NET Core MVC, ASP.NET Core Web APIs, Entity Framework Core, and for model validation and database schema configuration. 


Data Attributes are as follows:


1. **Required Attribute:** Ensures that a property must have a value. It prevents null or empty input for strings

example: \[Required]

&#x09; public string Name { get; set; }



2\. **StringLength Attribute:** Specifies the minimum and maximum length allowed for a string property.

example: \[StringLength(50, MinimumLength = 3)]

&#x09; public string Name { get; set; }



3\. **MaxLength Attribute:** Specifies the maximum number of characters allowed in a string or the maximum length of an array.

example: \[MaxLength(100)]

&#x09; public string Address { get; set; }



4\. **MinLength Attribute:** Specifies the minimum number of characters required.

example: \[MinLength(8)]

&#x09; public string Password { get; set; }



5\. **Range Attribute**: Restricts a numeric or date property to a specified range.

example: \[Range(18, 60)]

&#x09; public int Age { get; set; }



6\. **RegularExpression Attribute**: Validates a property based on a regular expression pattern.

example: \[RegularExpression(@"^\[0-9]{10}$",ErrorMessage = "Enter a valid 10-digit mobile number")]

&#x09; public string MobileNumber { get; set; }



7\. **EmailAddress Attribute**: Validates whether the entered value has a valid email address format.

example: \[EmailAddress]

&#x09; public string Email { get; set; }



8\. **Phone Attribute**: Validates a property as a phone number.

example: \[Phone]

&#x09; public string PhoneNumber { get; set; }



9\. **Compare Attribute**: Compares the value of one property with another property.

example:public string Password { get; set; }

&#x09;\[Compare("Password")]

&#x09;public string ConfirmPassword { get; set; }



10\. **Url Attribute**: Validates whether a property contains a valid URL format.

example: \[Url]

&#x09; public string Website { get; set; }



11\. **CreditCard Attribute**: Validates a credit card number format using a checksum algorithm.

example: \[CreditCard]

&#x09; public string CardNumber { get; set; }



12\. **DataType Attribute**: Specifies the type of data stored in a property. It can influence how data is displayed and edited in certain frameworks.

example: \[DataType(DataType.Date)]

&#x09; public DateTime DateOfBirth { get; set; }



13\. **Display Attribute**: Specifies a user-friendly display name for a model property.

example: \[Display(Name = "Customer Name")]

&#x09; public string Name { get; set; }



