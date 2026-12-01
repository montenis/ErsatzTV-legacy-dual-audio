using Microsoft.EntityFrameworkCore.Migrations;

namespace ErsatzTV.Infrastructure.Sqlite.Migrations;

public partial class Add_AllChannelAudioFields : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(name: "PreferredAudioTrack1", table: "Channel", type: "INTEGER", nullable: true);
        migrationBuilder.AddColumn<int>(name: "PreferredAudioTrack2", table: "Channel", type: "INTEGER", nullable: true);
        migrationBuilder.AddColumn<bool>(name: "DualAudioEnabled", table: "Channel", type: "INTEGER", nullable: false, defaultValue: false);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "PreferredAudioTrack1", table: "Channel");
        migrationBuilder.DropColumn(name: "PreferredAudioTrack2", table: "Channel");
        migrationBuilder.DropColumn(name: "DualAudioEnabled", table: "Channel");
    }
}
