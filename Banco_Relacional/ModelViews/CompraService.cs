using SQLite;
using Banco_Relacional.Models;
using SQLiteNetExtensionsAsync.Extensions;

namespace Banco_Relacional.ModelViews
{
    public class CompraService
    {
        private SQLiteAsyncConnection _db;
        private Lazy<Task> _init;

        public CompraService()
        {
            _init = new Lazy<Task>(Init);
        }

        public async Task Init()
        {
            if (_db != null)
                return;

            var path = Path.Combine(FileSystem.AppDataDirectory, "banco_relacional.db3");
            _db = new SQLiteAsyncConnection(path);
            await _db.CreateTableAsync<Compra>();
            await _db.CreateTableAsync<ItemCompra>();
        }

        public async Task InsertCompraAsync(Compra compra)
        {
            await _init.Value;
            await _db.InsertWithChildrenAsync(compra, recursive: true);
        }

        public async Task<List<Compra>> GetAllComprasAsync()
        {
            await _init.Value;
            return await _db.GetAllWithChildrenAsync<Compra>(recursive: true);
        }

        public async Task<Compra> GetCompraByIdAsync(int id)
        {
            await _init.Value;
            return await _db.Table<Compra>().Where(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task UpdateCompraAsync(Compra compra)
        {
            await _init.Value;
            await _db.UpdateAsync(compra);
        }

        public async Task DeleteCompraAsync(Compra compra)
        {
            await _init.Value;
            await _db.DeleteAsync(compra);
        }

    }
}
