using Godot;
using System;

public partial class Enemy : CharacterBody2D
{
	[Export] public int Speed = 50;
	[Export] public int WanderInterval = 1;
	[Export] public int MaxHealth { get; set; } = 50;
	public string AnimationType { get; set; } = "Normal";

	public int currentHealth;
	public ProgressBar healthBar;
	public enum State { Idle, Wander, Chase }
	public State currentState = State.Wander;
	public bool canDealDamage = true;
	public Timer damageCooldownTimer;
	public Vector2 direction = Vector2.Zero;
	public Node2D player;
	public Timer timer;
	public Random random = new();
	public CollisionShape2D collisionShape;
	public AnimatedSprite2D sprite;
	public Vector2 ScreenSize;
	public Area2D detectionArea;
	private bool isDead = false;



	public override void _Ready()
	{
		currentHealth = MaxHealth;
		healthBar = GetNode<ProgressBar>("HealthBar");
		healthBar.MaxValue = MaxHealth;
		healthBar.Value = currentHealth;

		player = GetTree().Root.GetNode<CharacterBody2D>("Main/Player");
		ScreenSize = GetViewportRect().Size;

		damageCooldownTimer = new Timer();
		damageCooldownTimer.WaitTime = 1.0;
		damageCooldownTimer.OneShot = true;
		damageCooldownTimer.Timeout += () => canDealDamage = true;
		AddChild(damageCooldownTimer);

		timer = GetNode<Timer>("Timer");
		timer.WaitTime = WanderInterval;
		timer.OneShot = false;
		timer.Timeout += OnTimerTimeout;
		timer.Start();

		collisionShape = GetNode<CollisionShape2D>("CollisionShape2D");

		sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		detectionArea = GetNode<Area2D>("detectionArea");
		detectionArea.BodyEntered += OnBodyEntered;
		detectionArea.BodyExited += OnBodyExited;

		ChooseNewDirection();
	}

	public void TakeDamage(int amount)
	{
		currentHealth -= amount;
		currentHealth = Mathf.Max(currentHealth, 0);
		if (isDead || !IsInstanceValid(healthBar))
			return;

		var tween = GetTree().CreateTween();
		tween.TweenProperty(healthBar, "value", currentHealth, 0.3);
		if (currentHealth == 0)
		{
			Die();
		}
	}
	public void Die()
	{
		isDead = true;
		QueueFree();
	}
	public override void _PhysicsProcess(double delta)
	{
		switch (currentState)
		{
			case State.Wander:
				Velocity = direction * Speed;
				break;
			case State.Chase:
				if (player != null)
				{
					Velocity = (GlobalPosition.DirectionTo(player.GlobalPosition)) * Speed;
				}
				break;
			case State.Idle:
				Velocity = Vector2.Zero;
				break;
		}
		MoveAndSlide();
		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			KinematicCollision2D collision = GetSlideCollision(i);
			if (collision.GetCollider() is Player playerScript)
			{
				if (canDealDamage)
				{
					playerScript.TakeDamage(10);
					canDealDamage = false;
					damageCooldownTimer.Start();
				}
			}
		}
		UpdateAnimation();
		if (sprite.Animation == "RunNormal")
		{
			SetCollision(new Vector2(8, 6), new Vector2(0, 15));
		}
		else
		{
			SetCollision(new Vector2(8, 6), new Vector2(-1, 1));
		}
		Position = new Vector2(
			Mathf.Clamp(Position.X, 0, ScreenSize.X),
			Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
		);
	}
	public void OnTimerTimeout()
	{
		if (currentState == State.Wander)
		{
			ChooseNewDirection();
		}
	}
	public void ChooseNewDirection()
	{
		if (random.NextDouble() < 0.5)
		{
			direction = Vector2.Zero;
		}
		else
		{
			direction = new Vector2
			(
				(float)(random.NextDouble() * 2 - 1),
				(float)(random.NextDouble() * 2 - 1)
			).Normalized();
		}
	}
	private void UpdateAnimation()
	{
		if (Velocity.Length() < 1)
		{
			sprite.Play("Idle" + AnimationType);
		}
		else
		{
			sprite.Play("Run" + AnimationType);
			sprite.FlipH = Velocity.X < 0;
		}
	}
	public void OnBodyEntered(Node2D body)
	{
		if (body.Name == "Player")
		{
			currentState = State.Chase;
		}
	}
	public void OnBodyExited(Node2D body)
	{
		if (body.Name == "Player")
		{
			currentState = State.Wander;
			ChooseNewDirection();
		}
	}
	public void Start(Vector2 position)
	{
		Position = position;
		Show();
		GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false;
	}
	public void SetCollision(Vector2 extents, Vector2 offset)
	{
		if (collisionShape.Shape is RectangleShape2D rectangle)
		{
			rectangle.Size = extents * 2;
			collisionShape.Position = offset;
		}
	}
}
