using EHealth.Pharmacy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EHealth.Pharmacy.Data;

public static class Seeder
{
    public const string PasswordConfigKey = "SeedStaffPassword";

    // The pharmacy's staff and their sign-in credentials, every one with the same demo password
    // (SeedStaffPassword, default "demo").
    public static void SeedStaff(AppDbContext db, IConfiguration config)
    {
        CreateStaffTables(db);
        if (db.PharmacyStaff.Any()) return;

        (Guid Id, string FirstName, string LastName, string Role, string Login)[] staff =
        [
            (Guid.Parse("00000000-0000-0000-0004-000000000001"), "Olivia", "Harris", "Pharmacist", "o.harris"),
            (Guid.Parse("00000000-0000-0000-0004-000000000002"), "Liam", "Moore", "Pharmacy manager", "l.moore"),
        ];
        var password = config[PasswordConfigKey] ?? "demo";
        var hasher = new PasswordHasher<PharmacyStaffCredential>();
        foreach (var s in staff)
        {
            db.PharmacyStaff.Add(new PharmacyStaff { Id = s.Id, FirstName = s.FirstName, LastName = s.LastName, Role = s.Role });
            var credential = new PharmacyStaffCredential { StaffId = s.Id, Login = s.Login };
            credential.PasswordHash = hasher.HashPassword(credential, password);
            db.PharmacyStaffCredentials.Add(credential);
        }
        db.SaveChanges();
    }

    // EnsureCreated makes the tables only in a new database file; in a file made before the staff came,
    // their tables are made here, as EnsureCreated makes them (see AppDbContext).
    private static void CreateStaffTables(AppDbContext db) => db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "PharmacyStaff" (
            "Id" TEXT NOT NULL CONSTRAINT "PK_PharmacyStaff" PRIMARY KEY,
            "FirstName" TEXT NOT NULL,
            "LastName" TEXT NOT NULL,
            "Role" TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS "PharmacyStaffCredentials" (
            "Id" TEXT NOT NULL CONSTRAINT "PK_PharmacyStaffCredentials" PRIMARY KEY,
            "StaffId" TEXT NOT NULL,
            "Login" TEXT NOT NULL,
            "PasswordHash" TEXT NOT NULL,
            CONSTRAINT "FK_PharmacyStaffCredentials_PharmacyStaff_StaffId" FOREIGN KEY ("StaffId") REFERENCES "PharmacyStaff" ("Id") ON DELETE CASCADE
        );
        CREATE UNIQUE INDEX IF NOT EXISTS "IX_PharmacyStaffCredentials_Login" ON "PharmacyStaffCredentials" ("Login");
        CREATE UNIQUE INDEX IF NOT EXISTS "IX_PharmacyStaffCredentials_StaffId" ON "PharmacyStaffCredentials" ("StaffId");
        """);
}
