using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using HMI_kuka.Models;

namespace HMI_kuka.Services
{
    public class ArticleDataService
    {
        private static readonly string _connectionString = "Data Source=articles.db";

        public ArticleDataService()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            string tableCmd = @"CREATE TABLE IF NOT EXISTS Articles (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    NumArticle TEXT NOT NULL,
                                    Name TEXT NOT NULL,
                                    Quantity INTEGER NOT NULL,
                                    DateModification TEXT NOT NULL
                                )";
            using var cmd = new SqliteCommand(tableCmd, connection);
            cmd.ExecuteNonQuery();
        }

        public List<Article> GetAll()
        {
            var articles = new List<Article>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            string query = "SELECT Id, NumArticle, Name, Quantity, DateModification FROM Articles";
            using var cmd = new SqliteCommand(query, connection);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                articles.Add(new Article
                {
                    Id = reader.GetInt32(0),
                    NumArticle = reader.GetString(1),
                    Name = reader.GetString(2),
                    Quantity = reader.GetInt32(3),
                    DateModification = DateTime.Parse(reader.GetString(4))
                });
            }
            return articles;
        }

        public void Add(Article article)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            string query = "INSERT INTO Articles (NumArticle, Name, Quantity, DateModification) VALUES (@num, @name, @qty, @date)";
            using var cmd = new SqliteCommand(query, connection);
            cmd.Parameters.AddWithValue("@num", article.NumArticle ?? "");
            cmd.Parameters.AddWithValue("@name", article.Name ?? "");
            cmd.Parameters.AddWithValue("@qty", article.Quantity);
            cmd.Parameters.AddWithValue("@date", article.DateModification.ToString("s"));
            cmd.ExecuteNonQuery();
        }

        public void Update(Article article)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            string query = "UPDATE Articles SET NumArticle = @NumArticle, Name = @Name, Quantity = @Quantity, DateModification = @DateModification WHERE Id = @Id";
            using var cmd = new SqliteCommand(query, connection);
            cmd.Parameters.AddWithValue("@NumArticle", article.NumArticle);
            cmd.Parameters.AddWithValue("@Name", article.Name);
            cmd.Parameters.AddWithValue("@Quantity", article.Quantity);
            cmd.Parameters.AddWithValue("@DateModification", article.DateModification.ToString("s"));
            cmd.Parameters.AddWithValue("@Id", article.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            string query = "DELETE FROM Articles WHERE Id = @Id";
            using var cmd = new SqliteCommand(query, connection);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
    }
}