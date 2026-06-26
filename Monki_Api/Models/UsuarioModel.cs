using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Monki_Api.Enums;

namespace Monki_Api.Models
{
    public class UsuarioModel 
    {
        public UsuarioModel()
        {
        }

        public UsuarioModel(string nombre, string apellidos, Sexo? sexo, String id, string? estudios)
        {
            this.nombre = nombre;
            this.apellidos = apellidos;
            this.sexo = sexo;
            this.id = id;
            this.estudios = estudios;
            this.mazos = new List<MazoModel>();
        }

        [Required]
        [MinLength(3, ErrorMessage = "El nombre debe tener al menos 3 caracteres.")]
        [MaxLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres.")]
        public string nombre { get; set; }

        [Required]
        [MinLength(3, ErrorMessage = "Los apellidos deben tener al menos 3 caracteres.")]
        [MaxLength(50, ErrorMessage = "Los apellidos no pueden tener más de 50 caracteres.")]
        public string apellidos { get; set; }

        public Sexo? sexo { get; set; }

        [Required]
        public String id { get; set; }

        public String? estudios { get; set; }

        public virtual List<MazoModel>? mazos { get; set; } = new List<MazoModel>();
    }
}
