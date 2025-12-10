using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace CinemaBookingApp.Data
{
    /// <summary>
    /// Локальный кэш для работы приложения без подключения к базе данных
    /// Сохраняет данные в JSON файлы для офлайн доступа
    /// </summary>
    public class LocalCache
    {
        private readonly string cacheDirectory;
        private const string CACHE_FOLDER = "LocalCache";
        
        public LocalCache()
        {
            // Создаем папку для кэша в директории приложения
            cacheDirectory = Path.Combine(Application.StartupPath, CACHE_FOLDER);
            if (!Directory.Exists(cacheDirectory))
            {
                Directory.CreateDirectory(cacheDirectory);
            }
        }
        
        #region Сохранение данных
        
        /// <summary>
        /// Сохраняет таблицу фильмов в кэш
        /// </summary>
        public void SaveMovies(DataTable movies)
        {
            try
            {
                var cacheData = ConvertDataTableToCache(movies);
                var json = JsonSerializer.Serialize(cacheData, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(GetCacheFilePath("movies.json"), json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения кэша фильмов: {ex.Message}", "Ошибка кэша", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        /// <summary>
        /// Сохраняет таблицу сеансов в кэш
        /// </summary>
        public void SaveScreenings(DataTable screenings)
        {
            try
            {
                var cacheData = ConvertDataTableToCache(screenings);
                var json = JsonSerializer.Serialize(cacheData, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(GetCacheFilePath("screenings.json"), json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения кэша сеансов: {ex.Message}", "Ошибка кэша", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        /// <summary>
        /// Сохраняет таблицу бронирований в кэш
        /// </summary>
        public void SaveBookings(DataTable bookings)
        {
            try
            {
                var cacheData = ConvertDataTableToCache(bookings);
                var json = JsonSerializer.Serialize(cacheData, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(GetCacheFilePath("bookings.json"), json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения кэша бронирований: {ex.Message}", "Ошибка кэша", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        /// <summary>
        /// Сохраняет таблицу пользователей в кэш
        /// </summary>
        public void SaveUsers(DataTable users)
        {
            try
            {
                var cacheData = ConvertDataTableToCache(users);
                var json = JsonSerializer.Serialize(cacheData, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(GetCacheFilePath("users.json"), json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения кэша пользователей: {ex.Message}", "Ошибка кэша", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        /// <summary>
        /// Сохраняет метаданные о времени последнего обновления
        /// </summary>
        public void SaveCacheMetadata(DateTime lastUpdate)
        {
            try
            {
                var metadata = new
                {
                    LastUpdate = lastUpdate,
                    CacheVersion = "1.0"
                };
                var json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(GetCacheFilePath("metadata.json"), json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения метаданных кэша: {ex.Message}", "Ошибка кэша", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        #endregion
        
        #region Загрузка данных
        
        /// <summary>
        /// Загружает таблицу фильмов из кэша
        /// </summary>
        public DataTable? LoadMovies()
        {
            return LoadFromCache("movies.json");
        }
        
        /// <summary>
        /// Загружает таблицу сеансов из кэша
        /// </summary>
        public DataTable? LoadScreenings()
        {
            return LoadFromCache("screenings.json");
        }
        
        /// <summary>
        /// Загружает таблицу бронирований из кэша
        /// </summary>
        public DataTable? LoadBookings()
        {
            return LoadFromCache("bookings.json");
        }
        
        /// <summary>
        /// Загружает таблицу пользователей из кэша
        /// </summary>
        public DataTable? LoadUsers()
        {
            return LoadFromCache("users.json");
        }
        
        /// <summary>
        /// Получает время последнего обновления кэша
        /// </summary>
        public DateTime? GetLastUpdateTime()
        {
            try
            {
                var filePath = GetCacheFilePath("metadata.json");
                if (!File.Exists(filePath)) return null;
                
                var json = File.ReadAllText(filePath);
                var metadata = JsonSerializer.Deserialize<CacheMetadata>(json);
                return metadata?.LastUpdate;
            }
            catch
            {
                return null;
            }
        }
        
        /// <summary>
        /// Проверяет, существует ли кэш
        /// </summary>
        public bool CacheExists()
        {
            return File.Exists(GetCacheFilePath("movies.json")) &&
                   File.Exists(GetCacheFilePath("screenings.json")) &&
                   File.Exists(GetCacheFilePath("bookings.json"));
        }
        
        #endregion
        
        #region Вспомогательные методы
        
        /// <summary>
        /// Преобразует DataTable в формат для кэширования
        /// </summary>
        private List<Dictionary<string, object?>> ConvertDataTableToCache(DataTable table)
        {
            var cacheData = new List<Dictionary<string, object?>>();
            
            foreach (DataRow row in table.Rows)
            {
                var rowData = new Dictionary<string, object?>();
                foreach (DataColumn column in table.Columns)
                {
                    var value = row[column];
                    // Преобразуем DBNull в null для JSON
                    rowData[column.ColumnName] = value == DBNull.Value ? null : value;
                }
                cacheData.Add(rowData);
            }
            
            return cacheData;
        }
        
        /// <summary>
        /// Загружает данные из кэша и преобразует в DataTable
        /// </summary>
        private DataTable? LoadFromCache(string fileName)
        {
            try
            {
                var filePath = GetCacheFilePath(fileName);
                if (!File.Exists(filePath)) return null;
                
                var json = File.ReadAllText(filePath);
                var cacheData = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(json);
                
                if (cacheData == null || cacheData.Count == 0) return null;
                
                // Создаем DataTable на основе первой записи
                var table = new DataTable();
                if (cacheData.Count > 0)
                {
                    foreach (var key in cacheData[0].Keys)
                    {
                        table.Columns.Add(key);
                    }
                    
                    // Заполняем таблицу данными
                    foreach (var rowData in cacheData)
                    {
                        var row = table.NewRow();
                        foreach (var kvp in rowData)
                        {
                            var element = kvp.Value;
                            object? value = null;
                            
                            if (element.ValueKind == JsonValueKind.String)
                                value = element.GetString();
                            else if (element.ValueKind == JsonValueKind.Number)
                            {
                                if (element.TryGetInt32(out int intVal))
                                    value = intVal;
                                else if (element.TryGetDecimal(out decimal decVal))
                                    value = decVal;
                            }
                            else if (element.ValueKind == JsonValueKind.True || element.ValueKind == JsonValueKind.False)
                                value = element.GetBoolean();
                            else if (element.ValueKind == JsonValueKind.Null)
                                value = DBNull.Value;
                            
                            row[kvp.Key] = value ?? DBNull.Value;
                        }
                        table.Rows.Add(row);
                    }
                }
                
                return table;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки кэша из {fileName}: {ex.Message}", "Ошибка кэша", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }
        
        /// <summary>
        /// Получает полный путь к файлу кэша
        /// </summary>
        private string GetCacheFilePath(string fileName)
        {
            return Path.Combine(cacheDirectory, fileName);
        }
        
        /// <summary>
        /// Очищает весь кэш
        /// </summary>
        public void ClearCache()
        {
            try
            {
                if (Directory.Exists(cacheDirectory))
                {
                    var files = Directory.GetFiles(cacheDirectory);
                    foreach (var file in files)
                    {
                        File.Delete(file);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка очистки кэша: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        #endregion
        
        #region Вспомогательные классы
        
        private class CacheMetadata
        {
            public DateTime LastUpdate { get; set; }
            public string CacheVersion { get; set; } = "1.0";
        }
        
        #endregion
    }
}

