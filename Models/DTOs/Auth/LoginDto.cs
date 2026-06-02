using System.ComponentModel.DataAnnotations;

namespace API.Models.DTOs.Auth;

    public class LoginDto
    {
        [Required(ErrorMessage ="O campo e-mail é obrigatório!")]
        public string Email { get; set;}
        [Required(ErrorMessage ="")]
        public string Senha { get; set;}
    }
