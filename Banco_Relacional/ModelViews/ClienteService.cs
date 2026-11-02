using SQLite;
using Banco_Relacional.Models;

namespace Banco_Relacional.ModelViews
{
    public class ClienteService
    {
        private SQLiteAsyncConnection _db;

        private Lazy<Task> _init;

        public ClienteService(){
            _init = new Lazy<Task>(Init);
        }

        public async Task Init()
        {
            if (_db != null)
                return;

            var path = Path.Combine(FileSystem.AppDataDirectory, "banco_relacional.db3");
            _db = new SQLiteAsyncConnection(path);
            await _db.CreateTableAsync<Cliente>();
        }

        public async Task InsertCLienteAsync(Cliente cliente)
        {
            await _init.Value;
            await _db.InsertAsync(cliente);
        }

        public async Task<List<Cliente>> GetAllClientesAsync()
        {
            await _init.Value;
            return await _db.Table<Cliente>().ToListAsync();
        }

        public async Task<Cliente> GetClienteByIdAsync(int id)
        {
            await _init.Value;
            return await _db.Table<Cliente>().Where(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task UpdateClienteAsync(Cliente cliente)
        {
            await _init.Value;
            await _db.UpdateAsync(cliente);
        }

        public async Task DeleteClienteAsync(Cliente cliente)
        {
            await _init.Value;
            await _db.DeleteAsync(cliente);
        }

    }
}
