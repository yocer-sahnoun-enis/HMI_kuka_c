using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace HMI_kuka.Services
{
    public class DefautDataService
    {
        private readonly string _connectionString = "Data Source=Alertes.db";

        public class Alerte
        {
            public int IdAlerte { get; set; }
            public int SystemeId { get; set; }
            public string CodeDefaut { get; set; }
            public string Description { get; set; }
            public int Colonne { get; set; }
        }

        // Méthode pour trouver une alerte par system_id et colonne
        public Alerte GetAlerteByPosition(int systemId, int colonne)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = new SqliteCommand(
                "SELECT id_alerte, systeme_id, code_defaut, description FROM Alertes WHERE systeme_id = @SystemId AND colonne = @Colonne",
                connection);

            command.Parameters.AddWithValue("@SystemId", systemId);
            command.Parameters.AddWithValue("@Colonne", colonne);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new Alerte
                {
                    IdAlerte = reader.GetInt32(0),
                    SystemeId = reader.GetInt32(1),
                    CodeDefaut = reader.GetString(2),
                    Description = reader.GetString(3),
                    Colonne = colonne
                };
            }

            return null;
        }

        // Méthode pour obtenir toutes les alertes
        public List<Alerte> GetAllAlertes()
        {
            var alertes = new List<Alerte>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = new SqliteCommand(
                "SELECT id_alerte, systeme_id, code_defaut, description, colonne FROM Alertes",
                connection);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                alertes.Add(new Alerte
                {
                    IdAlerte = reader.GetInt32(0),
                    SystemeId = reader.GetInt32(1),
                    CodeDefaut = reader.GetString(2),
                    Description = reader.GetString(3),
                    Colonne = reader.GetInt32(4)
                });
            }

            return alertes;
        }
    }
}