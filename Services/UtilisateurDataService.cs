using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using HMI_kuka.Models;

public class UtilisateurDataService
{
    private static readonly string _connectionString = "Data Source=utilisateurs.db";

    public UtilisateurDataService()
    {    
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        string tableCmd = @"CREATE TABLE IF NOT EXISTS Utilisateurs (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                Matricule TEXT NOT NULL,
                                Nom TEXT NOT NULL,
                                Prenom TEXT NOT NULL,
                                MotDePasse TEXT NOT NULL, 
                                Role TEXT NOT NULL
                            )";
        using var cmd = new SqliteCommand(tableCmd, connection);
        cmd.ExecuteNonQuery();

       // AjouterColonneSiManquante(connection, "Utilisateurs", "MotDePasse", "TEXT NOT NULL DEFAULT ''");
    }

    /*private void AjouterColonneSiManquante(SqliteConnection connection, string table, string colonne, string type)
    {
        try
        {
            string checkColumn = $@"
                SELECT COUNT(*) FROM pragma_table_info('{table}') 
                WHERE name = '{colonne}'";

            using var checkCmd = new SqliteCommand(checkColumn, connection);
            var exists = (long)checkCmd.ExecuteScalar();

            if (exists == 0)
            {
                string alterTable = $"ALTER TABLE {table} ADD COLUMN {colonne} {type}";
                using var alterCmd = new SqliteCommand(alterTable, connection);
                alterCmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de l'ajout de la colonne {colonne}: {ex.Message}");
        }
    }*/


public List<Utilisateur> GetAll()
    {
        var utilisateurs = new List<Utilisateur>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        string query = "SELECT Id, Matricule, Nom, Prenom, MotDePasse, Role FROM Utilisateurs";
        using var cmd = new SqliteCommand(query, connection);
        
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            utilisateurs.Add(new Utilisateur
            {
                Id = reader.GetInt32(0),
                Matricule = reader.GetString(1),
                Nom = reader.GetString(2),
                Prenom = reader.GetString(3),
                MotDePasse = reader.GetString(4), 
                Role = reader.GetString(5)
            });
        }
        return utilisateurs;
    }

    public void Add(Utilisateur user)
    {
        if (user.Role != "administrateur" && user.Role != "operateur")
            throw new ArgumentException("Le rôle doit être selectionné");

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        string query = "INSERT INTO Utilisateurs (Matricule, Nom, Prenom, MotDePasse, Role) VALUES (@mat, @nom, @pre, @mdp, @role)";
        using var cmd = new SqliteCommand(query, connection);
        cmd.Parameters.AddWithValue("@mat", user.Matricule ?? "");
        cmd.Parameters.AddWithValue("@nom", user.Nom ?? "");
        cmd.Parameters.AddWithValue("@pre", user.Prenom ?? "");
        cmd.Parameters.AddWithValue("@mdp", user.MotDePasse ?? ""); 
        cmd.Parameters.AddWithValue("@role", user.Role ?? "");
        cmd.ExecuteNonQuery();
    }

    public void Update(Utilisateur user)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        string query = "UPDATE Utilisateurs SET Matricule=@mat, Nom=@nom, Prenom=@pre, MotDePasse=@mdp, Role=@role WHERE Id=@id";
        using var cmd = new SqliteCommand(query, connection);
        cmd.Parameters.AddWithValue("@mat", user.Matricule ?? "");
        cmd.Parameters.AddWithValue("@nom", user.Nom ?? "");
        cmd.Parameters.AddWithValue("@pre", user.Prenom ?? "");
        cmd.Parameters.AddWithValue("@mdp", user.MotDePasse ?? ""); 
        cmd.Parameters.AddWithValue("@role", user.Role ?? "");
        cmd.Parameters.AddWithValue("@id", user.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        string query = "DELETE FROM Utilisateurs WHERE Id=@id";
        using var cmd = new SqliteCommand(query, connection);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }


}