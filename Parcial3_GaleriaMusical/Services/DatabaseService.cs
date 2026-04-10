using Parcial3_GaleriaMusical.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Parcial3_GaleriaMusical.Services
{
    internal class DatabaseService
    {
        private readonly SQLiteAsyncConnection database;
        public DatabaseService()
        {
            string dbPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "songs.db3");
            database = new SQLiteAsyncConnection(dbPath);
            database.CreateTableAsync<Song>().Wait();
        }
        // CREATE
        public async Task<int> SaveContactAsync(Song song)
        {
            if (song.Id != 0)
            {
                // Update
                return await database.UpdateAsync(song);
            }
            else
            {
                // Insert
                return await database.InsertAsync(song);
            }

        }
        // READ
        public async Task<List<Song>> GetSongsAsync()
        {
            return await database.Table<Song>().ToListAsync();
        }
        public async Task<Song> GetSongByIdAsync(int id)
        {
            return await database.Table<Song>()
            .Where(s => s.Id == id)
            .FirstOrDefaultAsync();

        }
        // DELETE
        public async Task<int> DeleteSongAsync(Song song)
        {
            return await database.DeleteAsync(song);
        }
        // SEARCH
        public async Task<List<Song>> SearchSongsAsync(string searchText)
        {
            return await database.Table<Song>()
            .Where(s => s.Title!.Contains(searchText) ||
            s.Artist!.Contains(searchText))
            .ToListAsync();
        }
    }
}
