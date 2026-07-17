using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExoApi.Models
{
    // O nome da tabela que você criou no MySQL é "projetos"
    [Table("projetos")] 
    public class Projeto
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("Titulo")]
        public string Titulo { get; set; }

        [Column("Descricao")]
        public string Descricao { get; set; }

        [Column("DataInicio")]
        public DateTime DataInicio { get; set; }
    }
}