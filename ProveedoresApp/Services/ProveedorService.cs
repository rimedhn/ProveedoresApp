using ProveedoresApp.Models;
using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;

namespace ProveedoresApp.Services
{
    public class ProveedorService
    {
        private readonly SQLiteAsyncConnection _db;

        public ProveedorService()
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "proveedores.db3");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Proveedor>().Wait();
        }

        public Task<List<Proveedor>> GetProveedoresAsync()
        {
            return _db.Table<Proveedor>().ToListAsync();
        }

        public Task<int> AddProveedorAsync(Proveedor proveedor)
        {
            return _db.InsertAsync(proveedor);
        }

        public Task<int> UpdateProveedorAsync(Proveedor proveedor)
        {
            return _db.UpdateAsync(proveedor);
        }

        public Task<int> DeleteProveedorAsync(Proveedor proveedor)
        {
            return _db.DeleteAsync(proveedor);
        }
    }
}
