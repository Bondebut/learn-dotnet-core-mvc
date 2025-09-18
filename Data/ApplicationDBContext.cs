using System;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Models;

namespace MyMvcApp.Data;

public class ApplicationDBContext : DbContext
{
    //ConnectionDbContext
    public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
    {

    }

    //Creation TB Student DbSet<Student> อันนี้คือไป getมาจากModel Student เพื่อมาสร้าง Student { get; set;}
    public DbSet<Student> Students { get; set; }

}
