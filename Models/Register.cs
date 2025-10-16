using System;
using System.ComponentModel.DataAnnotations;
namespace FormMVCProject.Models
{
    public class Register
    {
        public int Id{get;set;}
        [Required]
        public string? fullname{get;set;}
        [Required, EmailAddress]
        public string? email{get;set;}
        [Required]
        public string? phone{get;set;}
        [Required, DataType(DataType.Date)]
        public DateTime dob{get;set;}
        [Required]
        public string? gender{get;set;}
        public string? address{get;set;}
        [Required]
        public string? country{get;set;}
        [Required]
        public string? username{get;set;}
        [Required, DataType(DataType.Password)]
        public string? password{get;set;}
        [Compare("password",ErrorMessage="Passwords do not match")]
        [DataType(DataType.Password)]
        public string? confirmPassword{get;set;}
        public bool terms{get;set;}
    }
}
