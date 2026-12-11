using System.Collections.Generic;
[GlobalClass]

public partial class Render : Node
{
    [Export] public PackedScene ChunckScene { get; set; }
    [Export] public int Renderdistance { get; set; }
    [Export] public PackedScene PlayerScene { get; set; }
    private Dictionary<Vector2I, Chunck> _loadedChuncks = new Dictionary<Vector2I, Chunck>();
    private bool playerfoundmasage = false;
    private Vector2I _currentChunckCoord;
    public CharacterBody3D Player { get; private set; }
    public override void _Ready()
    {
        if (PlayerScene != null)
        {
            Player = PlayerScene.Instantiate<CharacterBody3D>();
            AddChild(Player);
            Player.GlobalPosition = new Vector3(0,10,0);
            GD.Print(" es geht");
        }
       
    }
    public override void _Process(double delta)
    {
        if (ChunckScene == null)
        {
            GD.PrintErr("keine chunk scene");
        }
        if (Player == null || ChunckScene == null) return;
        int playerChunckX = Mathf.FloorToInt(Player.GlobalPosition.X / Chunck.dimensions.X);
        int playerChunckZ = Mathf.FloorToInt(Player.GlobalPosition.Z / Chunck.dimensions.Z);
        Vector2I newPlayerChunckCoord = new Vector2I(playerChunckX, playerChunckZ);
        if (newPlayerChunckCoord != _currentChunckCoord || _loadedChuncks.Count == 0)
        {
            _currentChunckCoord = newPlayerChunckCoord;
            UpdateChuncks();
        }
    }
    public void UpdateChuncks()
    {
      
            HashSet<Vector2I> visibileChunckCoords = new HashSet<Vector2I>();
        for (int x = -Renderdistance; x <= Renderdistance; x++)
        {
            for (int z = -Renderdistance; z <= Renderdistance; z++)
            {
                Vector2I Coord = new Vector2I(_currentChunckCoord.X + x, _currentChunckCoord.Y + z);
                visibileChunckCoords.Add(Coord);
                if (!_loadedChuncks.ContainsKey(Coord))
                {
                    SpawnChunck(Coord);
                }
            }
        }
        List<Vector2I> chuncksToRemove = new List<Vector2I>();
        foreach(var entery in _loadedChuncks)
        {
            if (!visibileChunckCoords.Contains(entery.Key))
            {
                chuncksToRemove.Add(entery.Key);
            }
        }
        foreach(Vector2I coord in chuncksToRemove)
        {
            _loadedChuncks[coord].QueueFree();
            _loadedChuncks.Remove(coord);
        }
    }
        private void SpawnChunck(Vector2I coord)
    {
        int chunckSizeX = Chunck.dimensions.X;
        int chunckSizeZ = Chunck.dimensions.Z;
        Chunck newchunck = ChunckScene.Instantiate<Chunck>();
        float posX = coord.X * chunckSizeX;
        float posZ = coord.Y * chunckSizeZ;
        newchunck.Position = new Vector3 (posX,0,posZ);

        AddChild(newchunck);
        _loadedChuncks.Add(coord, newchunck);
    }
}