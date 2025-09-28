// See https://aka.ms/new-console-template for more information
using Microsoft.EntityFrameworkCore;
using migrations.AppContext;


Console.WriteLine("Hello, World!");
var ConnectionString = "Server=PRASANTH;Database=UserDetails;Trusted_Connection=True;TrustServerCertificate=True;";

    var optionsBuilder = new DbContextOptionsBuilder<UserDataContext>();
    optionsBuilder.UseSqlServer(ConnectionString);