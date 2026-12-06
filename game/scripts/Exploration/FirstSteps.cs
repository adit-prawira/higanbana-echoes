using Godot;

namespace HiganbanaEchoes.scripts.Exploration;

public partial class FirstSteps : Node3D
{
    public override void _Ready()
    {
        Marker3D spawnPoint = GetNode<Marker3D>("SpawnPoint");
        CharacterBody3D protagonist = GetNode<CharacterBody3D>("Protagonist");
        
        protagonist.GlobalPosition = spawnPoint.GlobalPosition;
    }
}