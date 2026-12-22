using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce.Migrations;

/// <inheritdoc />
public partial class _20261215135807_seed_categories : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("insert into Categories (Name, Description, status) values ('Mobiles', 'Duis consequat dui nec nisi volutpat eleifend.', 0);insert into Categories (Name, Description, status) values ('Laptops', 'In est risus, auctor sed.', 1);insert into Categories (Name, Description, status) values ('Tablets', 'Vivamus tortor.', 0);insert into Categories (Name, Description, status) values ('Cameras', 'Pellentesque viverra pede ac diam.', 0);insert into Categories (Name, Description, status) values ('Accessories', 'Duis consequat dui nec nisi volutpat eleifend.', 0);");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("delete from Categories");

    }
}
