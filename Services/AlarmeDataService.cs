using HMI_kuka.Models;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using System;

namespace HMI_kuka.Services
{
    public class AlarmeDataService
    {
        private readonly string _connectionString = "Data Source=alarmes.db";

        public AlarmeDataService()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            string tableCmd = @"CREATE TABLE IF NOT EXISTS Alarmes (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Temps TEXT NOT NULL,
                                    Message TEXT NOT NULL,
                                    Description TEXT NOT NULL,
                                    Source TEXT NOT NULL
                                )";
            using var cmd = new SqliteCommand(tableCmd, connection);
            cmd.ExecuteNonQuery();
        }

        public List<Alarme> GetAll()
        {
            var alarmes = new List<Alarme>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = new SqliteCommand("SELECT Id, Temps, Message, Description, Source FROM Alarmes ORDER BY Temps DESC", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                alarmes.Add(new Alarme
                {
                    Id = reader.GetInt32(0),
                    Temps = DateTime.Parse(reader.GetString(1)),
                    Message = reader.GetString(2),
                    Description = reader.GetString(3),
                    Source = reader.GetString(4)
                });
            }
            return alarmes;
        }

        public void Add(Alarme alarme)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = new SqliteCommand(
                "INSERT INTO Alarmes (Temps, Message, Description, Source) VALUES (@Temps, @Message, @Description, @Source)",
                connection);

            command.Parameters.AddWithValue("@Temps", alarme.Temps.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@Message", alarme.Message);
            command.Parameters.AddWithValue("@Description", alarme.Description);
            command.Parameters.AddWithValue("@Source", alarme.Source);

            command.ExecuteNonQuery();
        }

        // Optionnel : Méthode pour supprimer les anciennes alarmes
        public void ClearOldAlarmes(int daysToKeep = 30)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = new SqliteCommand(
                "DELETE FROM Alarmes WHERE Temps < datetime('now', '-' || @Days || ' days')",
                connection);

            command.Parameters.AddWithValue("@Days", daysToKeep);
            command.ExecuteNonQuery();
        }
    }
}