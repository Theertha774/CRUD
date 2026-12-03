using System.ComponentModel.DataAnnotations;

namespace CRUD.Models
{
    public class Category
    {
        [Key]
        public int C_Id { get; set; }
        public string C_Name{ get; set; }
         
        public string description{ get; set;}
       
    }
} 