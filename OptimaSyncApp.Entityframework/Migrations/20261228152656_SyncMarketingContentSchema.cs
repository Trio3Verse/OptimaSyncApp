using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OptimaSyncApp.Entityframework.Migrations
{
    /// <inheritdoc />
    public partial class SyncMarketingContentSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contents_AspNetUsers_AssignedById",
                table: "Contents");

            migrationBuilder.DropForeignKey(
                name: "FK_Contents_AspNetUsers_CostConfirmedById",
                table: "Contents");

            migrationBuilder.DropForeignKey(
                name: "FK_Contents_AspNetUsers_PublishedById",
                table: "Contents");

            migrationBuilder.DropIndex(
                name: "IX_Contents_MarketingPlanId",
                table: "Contents");

            migrationBuilder.RenameColumn(
                name: "script",
                table: "Contents",
                newName: "Script");

            migrationBuilder.RenameColumn(
                name: "cost",
                table: "Contents",
                newName: "Cost");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Contents",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Contents",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Contents",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ChannelId",
                table: "Contents",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_Contents_MarketingPlanId_ChannelId_Title",
                table: "Contents",
                columns: new[] { "MarketingPlanId", "ChannelId", "Title" },
                unique: true,
                filter: "[ChannelId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Contents_OrganizationId_Status",
                table: "Contents",
                columns: new[] { "OrganizationId", "Status" });

            migrationBuilder.AddForeignKey(
                name: "FK_Contents_AspNetUsers_AssignedById",
                table: "Contents",
                column: "AssignedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contents_AspNetUsers_CostConfirmedById",
                table: "Contents",
                column: "CostConfirmedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contents_AspNetUsers_PublishedById",
                table: "Contents",
                column: "PublishedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contents_AspNetUsers_AssignedById",
                table: "Contents");

            migrationBuilder.DropForeignKey(
                name: "FK_Contents_AspNetUsers_CostConfirmedById",
                table: "Contents");

            migrationBuilder.DropForeignKey(
                name: "FK_Contents_AspNetUsers_PublishedById",
                table: "Contents");

            migrationBuilder.DropIndex(
                name: "IX_Contents_MarketingPlanId_ChannelId_Title",
                table: "Contents");

            migrationBuilder.DropIndex(
                name: "IX_Contents_OrganizationId_Status",
                table: "Contents");

            migrationBuilder.RenameColumn(
                name: "Script",
                table: "Contents",
                newName: "script");

            migrationBuilder.RenameColumn(
                name: "Cost",
                table: "Contents",
                newName: "cost");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Contents",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Contents",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Contents",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ChannelId",
                table: "Contents",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contents_MarketingPlanId",
                table: "Contents",
                column: "MarketingPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contents_AspNetUsers_AssignedById",
                table: "Contents",
                column: "AssignedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Contents_AspNetUsers_CostConfirmedById",
                table: "Contents",
                column: "CostConfirmedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Contents_AspNetUsers_PublishedById",
                table: "Contents",
                column: "PublishedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
