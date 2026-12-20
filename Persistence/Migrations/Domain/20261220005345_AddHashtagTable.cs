using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations.Domain;

/// <inheritdoc />
public partial class _20261220005345_AddHashtagTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Hashtags",
            columns: table => new
            {
                HashtagId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                Nome = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                NomeNormalizado = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Hashtags", x => x.HashtagId);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "TarefaHashtags",
            columns: table => new
            {
                TarefaId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                HashtagId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TarefaHashtags", x => new { x.TarefaId, x.HashtagId });
                table.ForeignKey(
                    name: "FK_TarefaHashtags_Hashtags_HashtagId",
                    column: x => x.HashtagId,
                    principalTable: "Hashtags",
                    principalColumn: "HashtagId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_TarefaHashtags_Tarefas_TarefaId",
                    column: x => x.TarefaId,
                    principalTable: "Tarefas",
                    principalColumn: "TarefaId",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_Hashtags_NomeNormalizado",
            table: "Hashtags",
            column: "NomeNormalizado",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TarefaHashtags_HashtagId",
            table: "TarefaHashtags",
            column: "HashtagId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "TarefaHashtags");

        migrationBuilder.DropTable(
            name: "Hashtags");
    }
}
