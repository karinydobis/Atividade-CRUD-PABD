using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace atividadeCRUD.Models.Dtos
{

    public class EmpresaDto
    {
        [Required(ErrorMessage = "A Razão Social é obrigatória")]
        public required string razaoSocial { get; set; }

        [Required(ErrorMessage = "O Nome Fantasia é obrigatório")]
        public required string nomeFantasia { get; set; }

        [Required(ErrorMessage = "O CNPJ é obrigatório")]
        [MinLength(14, ErrorMessage = "O CNPJ deve ter 14 caracteres.")]
        public required string cnpj { get; set; }
        public string inscricaoEstadual { get; set; }

        [Required(ErrorMessage = "O Telefone é obrigatório")]
        [MinLength(11, ErrorMessage = "O Telefone deve ter 11 caracteres.")]
        public required string telefone { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório")]
        [EmailAddress(ErrorMessage = "Formato Inválido!")]
        public required string email { get; set; }

        [Required(ErrorMessage = "A cidade é obrigatório")]
        public required string cidade {get; set;}

        [Required(ErrorMessage = "O Estado obrigatório")]
        public required string estado {get; set;}

        [Required(ErrorMessage = "O CEP é obrigatório")]
        public required string cep {get; set; }
    }

}
