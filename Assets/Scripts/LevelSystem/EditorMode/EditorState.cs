public sealed class EditorState
{
    public ObjectType CurrentTool { get; set; } = ObjectType.Ground;
    public TilePosition? FirstPortalCell { get; set; }

    /// <summary>
    /// Case sur laquelle un clic vient d'être reçu sur un portail existant, en attente de savoir
    /// s'il s'agit d'un simple clic (démarrage de liaison) ou d'un double-clic (édition des propriétés).
    /// Permet à PortalTool et PropertyTool de se coordonner sans se marcher dessus.
    /// </summary>
    public TilePosition? PendingPortalLinkCell { get; set; }
    public float PendingPortalLinkTime { get; set; }
    public TilePosition? SuppressEraseCell { get; set; }
}