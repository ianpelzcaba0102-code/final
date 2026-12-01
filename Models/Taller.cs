namespace TallerescExtracurriculares.Models;

public class Taller
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Imagen { get; set; } = string.Empty;
    public int IdCategoria { get; set; }
    public bool Activo { get; set; }
    public string NombreCategoria { get; set; } = string.Empty;
}
