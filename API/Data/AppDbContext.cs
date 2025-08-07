using System;
using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

//////////////// This is old method of creating constructor ///////////////////

// <param name="options"></param>
// public class AppDbContext :DbContext
// {
//     public AppDbContext(DbContextOptions options) : base(options)
//     {

//     }
// }

///////////////////// New method of constructor ////////////////
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<AppUser> Users { get; set; }
}