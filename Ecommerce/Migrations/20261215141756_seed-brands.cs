using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce.Migrations;

/// <inheritdoc />
public partial class _20261215141756_seedbrands : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("insert into Brands (Name, Description, Status) values ('Apple', 'Morbi porttitor lorem id ligula.', 1);insert into Brands (Name, Description, Status) values ('Samsung', 'Etiam justo.', 1);insert into Brands (Name, Description, Status) values ('Oppo', 'Integer non velit.', 1);insert into Brands (Name, Description, Status) values ('Dell', 'Maecenas leo odio.', 0);insert into Brands (Name, Description, Status) values ('Hp', 'Vivamus metus arcu.', 1);");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("delete from Brands");

    }
}
