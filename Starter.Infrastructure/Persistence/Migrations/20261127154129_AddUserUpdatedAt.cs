using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Starter.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class AddUserUpdatedAt : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAt",
            table: "Users",
            type: "TEXT",
            nullable: true);

        migrationBuilder.Sql("UPDATE Users SET UpdatedAt = CreatedAt");

        migrationBuilder.AlterColumn<DateTimeOffset>(
            name: "UpdatedAt",
            table: "Users",
            type: "TEXT",
            nullable: false,
            oldClrType: typeof(DateTimeOffset),
            oldType: "TEXT",
            oldNullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "UpdatedAt",
            table: "Users");
    }
}
