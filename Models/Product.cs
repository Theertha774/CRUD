using System.ComponentModel.DataAnnotations;

namespace CRUD.Models
{
    public class Product
    {
        [Key]
        public int  P_Id{get;set;}
        public int C_Id { get; set; }
        public string P_Name{ get; set; }
       
    }
} 