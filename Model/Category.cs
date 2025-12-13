using System.ComponentModel.DataAnnotations;

namespace webDemo.Model;

public class Category
{
    public int Id {get; set;}
    [Required (ErrorMessage = "Please fill category name")] 
    public string Name {get; set;}
}