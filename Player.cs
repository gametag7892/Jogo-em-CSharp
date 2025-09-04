using Godot;
using System;

public partial class Player : CharacterBody2D
{
  
	[Export] public int Speed { get; set; } = 100;

	[Export] public int RunSpeed { get; set; } = 200;

	[Export] public int AttackDashSpeed { get; set; } = 0;

	[Export] public float AttackDashDuration { get; set; } = 0.4f;

	[Export] public float AttackDuration { get; set; } = 0.6f; // Tempo total do ataque

	[Export] public float AttackCooldown { get; set; } = 0.9f; // Tempo entre ataques
	
	[Export] public int MaxHealth = 100;
	
	public int currentHealth;
	private ProgressBar healthBar;
	private bool isDead = false;
	private Area2D attackArea;
	
	public Vector2 ScreenSize;
	private Vector2 lastDirection = Vector2.Right;

	// Controle de estados
	private bool isAttacking = false;
	private bool isAttackDashing = false;
	private float attackCooldownTimer = 0f;
	private float attackDashTimer = 0f;
	private float attackTimer = 0f;

	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size;
		
		attackArea = GetNode<Area2D>("AttackArea");
		attackArea.Monitoring = false;
		attackArea.BodyEntered += OnAttackAreaBodyEntered;
		
		currentHealth = MaxHealth;
		healthBar = GetNode<ProgressBar>("/root/Main/CanvasLayer/healthBar");
		UpdateHealthBar();
	}
	public void TakeDamage(int amount)
	{
		currentHealth -= amount;
		if(currentHealth < MaxHealth * 0.3)
			healthBar.Modulate = new Color(1, 0.2f, 0.2f);
		else
			healthBar.Modulate = new Color(1, 1, 1);
		if(currentHealth < 0)
			currentHealth = 0;
		
		UpdateHealthBar();
		
		if(currentHealth == 0)
			Die();
	}
	
	public void UpdateHealthBar()
	{
		if (isDead || !IsInstanceValid(healthBar))
			return;

		var tween = GetTree().CreateTween();
		tween.TweenProperty(healthBar, "value", currentHealth, 0.3);
	}
	
	public async void Die()
	{
		isDead = true;
		var animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		GD.Print("Player morreu!");

		animatedSprite.Animation = "die_down";
		animatedSprite.Play();

		// Se a animação estiver em loop, este await vai travar
		await ToSignal(animatedSprite, AnimatedSprite2D.SignalName.AnimationFinished);

		GD.Print("Animação de morte terminou");
		QueueFree();
	}
			

	public override void _Process(double delta)
	{
		if(isDead)
		{
			return;
		}
		var velocity = Vector2.Zero;
		var animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		bool running = Input.IsActionPressed("correr");
		int currentSpeed = running ? RunSpeed : Speed;

		if (isAttacking)
		{
			attackTimer -= (float)delta;
			if (attackTimer <= 0)
			{
				isAttacking = false;
				attackArea.Monitoring = false;
			}
		}

		if (isAttackDashing)
		{
			Position += lastDirection.Normalized() * AttackDashSpeed * (float)delta;
			attackDashTimer -= (float)delta;

			if (attackDashTimer <= 0)
			{
				isAttackDashing = false;
			}
		}

		if (Input.IsActionJustPressed("atacar") && !isAttacking && attackCooldownTimer <= 0)
		{
			StartAttack();
		}

		// Atualiza o cooldown do ataque
		if (attackCooldownTimer > 0)
		{
			attackCooldownTimer -= (float)delta;
		}

		if (Input.IsActionPressed("direita"))
			velocity.X += 1;
		if (Input.IsActionPressed("esquerda"))
			velocity.X -= 1;
		if (Input.IsActionPressed("trás"))
			velocity.Y += 1;
		if (Input.IsActionPressed("frente"))
			velocity.Y -= 1;

		if (velocity.Length() > 0)
		{
			velocity = velocity.Normalized() * currentSpeed;
			Position += velocity * (float)delta;

			lastDirection = velocity;

			animatedSprite.Play();

			if (!isAttacking)
			{
				if(currentHealth != 0)
				{
					if (Mathf.Abs(velocity.X) > Mathf.Abs(velocity.Y))
					{
						animatedSprite.Animation = running ? "run_side" : "walk_side";
						animatedSprite.FlipH = velocity.X < 0;
						animatedSprite.FlipV = false;
					}
					else if (velocity.Y < 0)
					{
						animatedSprite.Animation = running ? "run_up" : "walk_up";
					}
					else
					{
						animatedSprite.Animation = running ? "run_down" : "walk_down";
					}	
				}
			}
		}
		else
		{
			if (!isAttacking)
			{
				if(currentHealth != 0)
				{
					if (Mathf.Abs(lastDirection.X) > Mathf.Abs(lastDirection.Y))
					{
						animatedSprite.Animation = "idle_side";
						animatedSprite.FlipH = lastDirection.X < 0;
						animatedSprite.FlipV = false;
					}
					else if (lastDirection.Y < 0)
					{
						animatedSprite.Animation = "idle_up";
					}
					else
					{
						animatedSprite.Animation = "idle_down";
					}	
				}
			}
		}
		if(isAttacking)
		{
			// Durante o ataque, mantém a animação de ataque
			if (Mathf.Abs(lastDirection.X) > Mathf.Abs(lastDirection.Y))
			{
				animatedSprite.Animation = "attack_side";
				animatedSprite.FlipH = lastDirection.X < 0;
				animatedSprite.FlipV = false;
			}
			else if (lastDirection.Y < 0)
			{
				animatedSprite.Animation = "attack_up";
			}
			else
			{
				animatedSprite.Animation = "attack_down";
			}
			

			animatedSprite.Play();
		}
		
		Position = new Vector2(
			Mathf.Clamp(Position.X, 0, ScreenSize.X),
			Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
		);
	}

	public void StartAttack()
	{
		isAttacking = true;
		isAttackDashing = true;
		attackDashTimer = AttackDashDuration;
		attackTimer = AttackDuration;
		attackCooldownTimer = AttackCooldown; // Ativa o cooldown

		attackArea.Monitoring = true;

		Vector2 rawDirection = lastDirection;

		// Escolhe a direção dominante (horizontal ou vertical)
		if (Mathf.Abs(rawDirection.X) > Mathf.Abs(rawDirection.Y))
		{
			// Horizontal
			lastDirection = new Vector2(Mathf.Sign(rawDirection.X), 0);
		}
		else
		{
			// Vertical
			lastDirection = new Vector2(0, Mathf.Sign(rawDirection.Y));
		}

		// Ajusta rotação da área de ataque com base na direção
		if (lastDirection == Vector2.Right)
			attackArea.Rotation = Mathf.Pi / 2f;
		else if (lastDirection == Vector2.Left)
			attackArea.Rotation = -Mathf.Pi / 2f;
		else if (lastDirection == Vector2.Up)
			attackArea.Rotation = 0f;
		else if (lastDirection == Vector2.Down)
			attackArea.Rotation = Mathf.Pi;

		_ = EndAttackAsync(); 			
	}

	public async System.Threading.Tasks.Task EndAttackAsync()
	{
		var animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		// Aguarda a animação de ataque terminar
		await ToSignal(animatedSprite, AnimatedSprite2D.SignalName.AnimationFinished);

		isAttacking = false;
		isAttackDashing = false;
		attackArea.Monitoring = false;
	}
	public void Start(Vector2 position)
	{
		Position = position;
		Show();
		GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false;
	}
	public void OnAttackAreaBodyEntered(Node2D body)
	{
		if(isAttacking && body is Enemy enemy)
		{
			enemy.TakeDamage(20);
		}
	}
}
