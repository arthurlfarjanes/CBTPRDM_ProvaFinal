// Autores: Adriano Junior de Souza Almeida e Arthur Lanzilotti Farjanes

using CBTPRDM_ProvaFinal.Models;
using SQLite;

namespace CBTPRDM_ProvaFinal.Data
{
    public class LivroDatabase
    {
        private SQLiteAsyncConnection? _database;

        private string GetDatabasePath()
        {
#if WINDOWS
            // Sobe a partir da pasta de execução (bin\Debug\...) até encontrar a pasta raiz do projeto (.csproj)
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !dir.GetFiles("*.csproj").Any())
            {
                dir = dir.Parent;
            }

            if (dir != null)
            {
                return Path.Combine(dir.FullName, "livros_cbtprdm.db3");
            }
#endif
            // No Android/iOS (ou se não encontrar o .csproj), usa a pasta padrão do sistema
            return Path.Combine(FileSystem.AppDataDirectory, "livros_cbtprdm.db3");
        }

        private async Task InitAsync()
        {
            if (_database is not null)
                return;

            var dbPath = GetDatabasePath();
            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTableAsync<Livro>();
        }

        public async Task<List<Livro>> GetLivrosAsync()
        {
            await InitAsync();
            return await _database!.Table<Livro>().OrderByDescending(l => l.Id).ToListAsync();
        }

        public async Task<int> SaveLivroAsync(Livro livro)
        {
            await InitAsync();
            if (livro.Id != 0)
                return await _database!.UpdateAsync(livro);
            else
                return await _database!.InsertAsync(livro);
        }

        public async Task<int> DeleteLivroAsync(Livro livro)
        {
            await InitAsync();
            return await _database!.DeleteAsync(livro);
        }
    }
}