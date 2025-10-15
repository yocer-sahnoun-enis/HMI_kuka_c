using System.ComponentModel.DataAnnotations;

public class Utilisateur
{
    [Key]
    public int Id { get; set; }
    public string Matricule { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public string MotDePasse { get; set; }

    public string Role { get; set; } 
}