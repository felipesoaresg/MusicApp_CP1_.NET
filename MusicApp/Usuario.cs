namespace MusicApp;

public class Usuario
{
    public int IdUsuario { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Senha { get; set; }
    public DateOnly DataNascimento { get; set; }
    public string Plano { get; set; } = "free";
    
    public ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
}