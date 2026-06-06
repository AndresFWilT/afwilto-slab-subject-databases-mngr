namespace Domain.Model;

public sealed class CharacterRole
{
    public int CharacterId { get; set; }
    public string PlayId { get; set; } = string.Empty;
    public string CharacterName { get; set; } = string.Empty;
}
