using ALMV_API.Domain.Enumerators;

namespace ALMV_API.Domain.DTO.Usuario
{
    public class UsuarioAtualizarDTO
    {
        public Guid ID { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Login {  get; set; } = string.Empty;
        public string Senha {  get; set; } = string.Empty;
        public EnumPerfilUsuario Perfil { get; set; }
        public EnumStatusUsuario Status { get; set; }
    }
}
