using Godot;
using System;

public partial class EnemySpawner : Node2D
{
    [Export] public PackedScene EnemyScene; // Apenas uma cena base de inimigo
    [Export] public int NumberOfEnemies = 5;
    [Export] public Vector2 SpawnAreaSize = new Vector2(800, 600);

    // Lista com os tipos possíveis de animação de inimigos
    private string[] enemyTypes = { "Normal", "_mage"};

    public override void _Ready()
    {
        for (int i = 0; i < NumberOfEnemies; i++)
        {
            SpawnRandomEnemy();
        }
    }

    private void SpawnRandomEnemy()
    {
        if (EnemyScene == null)
        {
            GD.PrintErr("EnemyScene não atribuída no editor!");
            return;
        }

        // Instanciar o inimigo
        Enemy enemy = (Enemy)EnemyScene.Instantiate();

        // Definir posição aleatória dentro da área de spawn
        enemy.Position = new Vector2(
            (float)GD.RandRange(0, SpawnAreaSize.X),
            (float)GD.RandRange(0, SpawnAreaSize.Y)
        );

        // Escolher tipo de animação aleatório (Normal, Mage, etc)
        int randomTypeIndex = (int)(GD.Randi() % (ulong)enemyTypes.Length);
        enemy.AnimationType = enemyTypes[randomTypeIndex];

        // Adicionar o inimigo à cena
        AddChild(enemy);
    }
}