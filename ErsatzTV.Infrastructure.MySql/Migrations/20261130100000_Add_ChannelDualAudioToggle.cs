using Microsoft.EntityFrameworkCore.Migrations;

namespace ErsatzTV.Infrastructure.MySql.Migrations;

public partial class Add_ChannelDualAudioToggle : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.AddColumn<bool>(
            name: "DualAudioEnabled",
            table: "Channel",
            type: "tinyint(1)",
            nullable: false,
            defaultValue: false);

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropColumn(name: "DualAudioEnabled", table: "Channel");
}
