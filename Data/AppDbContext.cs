using AAACAStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AAACAStoreApi.Data;

public class AppDbContext : DbContext

{

// Construtor que recebe as opções de configuração.

// Essas opções (qual banco usar, connection string, etc.)

// são injetadas pelo sistema de Injeção de Dependência do .NET.

// Você não chama esse construtor manualmente — o .NET faz isso.

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)

    {

        // Repassa as opções para o construtor da classe pai (DbContext)

    }



// DbSet<Produto> representa a tabela "Produtos" no banco de dados.

//

// O que é um DbSet?

// É uma coleção que o EF mapeia diretamente para uma tabela.

// Através do DbSet, você pode:

//   _context.Produtos.ToListAsync()         → SELECT * FROM "Produtos"

//   _context.Produtos.FindAsync(id)         → SELECT * FROM "Produtos" WHERE Id = @id

//   _context.Produtos.Add(produto)          → prepara um INSERT

//   _context.Produtos.Remove(produto)       → prepara um DELETE

//   _context.SaveChangesAsync()             → executa as operações pendentes no banco

//

// O nome da propriedade ("Produtos") define o nome da tabela no banco.

    public DbSet<Produto> Produtos { get; set; }
}