using SQLite;
using Banco_Relacional.Models;

namespace Banco_Relacional.ModelViews
{
    public class ProdutoService
    {
        private SQLiteAsyncConnection _db;
        private Lazy<Task> _init;
        public ProdutoService()
        {
            _init = new Lazy<Task>(Init);
        }

        public async Task Init()
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, "banco_relacional.db3");
            _db = new SQLiteAsyncConnection(path);
            await _db.CreateTableAsync<Produto>();
        }

        public async Task InsertProdutoAsync(Produto produto)
        {
            await _init.Value;
            await _db.InsertAsync(produto);
        }

        public async Task<List<Produto>> GetAllProdutosAsync()
        {
            await _init.Value;
            return await _db.Table<Produto>().ToListAsync();
        }

        public async Task<Produto> GetProdutoByIdAsync(int id)
        {
            await _init.Value;
            return await _db.Table<Produto>().Where(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task<int> UpdateProdutoAsync(Produto produto)
        {
            await _init.Value;
            return await _db.UpdateAsync(produto);
        }

        public async Task DeleteProdutoAsync(Produto produto)
        {
            await _init.Value;
            await _db.DeleteAsync(produto);
        }
    }
}
