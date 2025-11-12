using GraphQLDemo.Domain;
using GraphQLDemo.Infrastructure.Translators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GraphQLDemo.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);

            var enums = Assembly.GetAssembly(typeof(Entity)).ExportedTypes.Where(t => t.IsEnum).ToList();
            foreach (var @enum in enums)
            {
                MethodInfo method = typeof(NpgsqlModelBuilderExtensions).GetMethod(nameof(NpgsqlModelBuilderExtensions.HasPostgresEnum), BindingFlags.Static | BindingFlags.Public, [typeof(ModelBuilder), typeof(string), typeof(string), typeof(INpgsqlNameTranslator)]);
                MethodInfo generic = method.MakeGenericMethod(@enum);
                generic.Invoke(this, [modelBuilder, null, null, new UppercaseEnumNameTranslator()]);
            }
        }
    }
}
