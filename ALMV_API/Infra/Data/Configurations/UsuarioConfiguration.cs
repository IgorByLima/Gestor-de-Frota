using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ALMV_API.Domain.Entities;

namespace ALMV_API.Infra.Data.Configurations
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nome).IsRequired().HasMaxLength(100);

            builder.Property(p => p.Senha).IsRequired();
            // implementar lógica para valor mínimo de caracteres e criptografia para banco de dados, se necessário

            builder.Property(p => p.ChaveResetSenha).IsRequired(false);

            builder.Property(p => p.Perfil).IsRequired();

            builder.ToTable("TAB_Usuario");
        }
    }
}
