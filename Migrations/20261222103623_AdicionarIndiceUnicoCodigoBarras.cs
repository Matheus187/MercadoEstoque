using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MercadoEstoque.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarIndiceUnicoCodigoBarras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Produtos_CodigoBarras",
                table: "Produtos",
                column: "CodigoBarras",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Produtos_CodigoBarras",
                table: "Produtos");
        }
    }
}
