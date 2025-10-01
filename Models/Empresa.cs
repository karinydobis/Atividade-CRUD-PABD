using System.ComponentModel.DataAnnotations.Schema;

namespace atividadeCRUD.Models
{
    [Table("empresa")]
    public class Empresa
    {
        [Column("id_emp")]
        public int id { get; set; }

        [Column("razaoSocial_emp")]
        public required string razaoSocial { get; set; }

        [Column("nomeFantasia_emp")]
        public required string nomeFantasia { get; set; }

        [Column("cnpj_emp")]
        public required string cnpj { get; set; }

        [Column("inscricaoEstadual_emp")]
        public string? inscricaoEstadual { get; set; }

        [Column("telefone_emp")]
        public required string telefone { get; set; }

        [Column("email_emp")]
        public required string email { get; set; }

        [Column("cidade_emp")]
        public string cidade { get; set; }

        [Column("estado_emp")]
        public string estado { get; set; }

        [Column("cep_emp")]
        public string cep { get; set; }

        [Column("dataCadastro_emp")]
        public DateTime dataCadastro {  get; set; }
    }
}
