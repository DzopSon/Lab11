using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Lab11.Models;

namespace Lab11.Data
{
    public static class Database
    {
        private static readonly string _dbPath = "samples.db";
        private static readonly string _connectionString = $"Data Source={_dbPath}";

        static Database()
        {
            EnsureDatabase();
        }

        private static void EnsureDatabase()
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Samples (
                    Id TEXT PRIMARY KEY,
                    Name TEXT NOT NULL,
                    Type TEXT NOT NULL,
                    DateTaken TEXT NOT NULL,
                    Description TEXT
                );";
            cmd.ExecuteNonQuery();
        }

        public static List<Sample> GetAllSamples()
        {
            var list = new List<Sample>();
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, Type, DateTaken, Description FROM Samples ORDER BY DateTaken DESC;";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Sample
                {
                    Id = reader.GetString(0),
                    Name = reader.GetString(1),
                    Type = reader.GetString(2),
                    DateTaken = DateTime.Parse(reader.GetString(3)),
                    Description = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                });
            }
            return list;
        }

        public static void AddOrUpdateSample(Sample s)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Samples (Id, Name, Type, DateTaken, Description)
                VALUES ($id, $name, $type, $date, $desc)
                ON CONFLICT(Id) DO UPDATE SET
                    Name = excluded.Name,
                    Type = excluded.Type,
                    DateTaken = excluded.DateTaken,
                    Description = excluded.Description;";
            cmd.Parameters.AddWithValue("$id", s.Id);
            cmd.Parameters.AddWithValue("$name", s.Name);
            cmd.Parameters.AddWithValue("$type", s.Type);
            cmd.Parameters.AddWithValue("$date", s.DateTaken.ToString("o"));
            cmd.Parameters.AddWithValue("$desc", s.Description ?? string.Empty);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteSample(string id)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Samples WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
