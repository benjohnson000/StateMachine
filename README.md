# State Machine

A small, enum-keyed state machine for Unity. For personal use.

## Install

In Unity: **Window > Package Manager > + > Add package from git URL...** and paste:

    https://github.com/benjohnson000/StateMachine.git

Or add it to your project's `Packages/manifest.json`:

    "com.benjohnson.saveload": "https://github.com/benjohnson000/StateMachine.git"

## Usage

`StateMachine<TEnum>` is a plain C# class. A `MonoBehaviour` owns it and ticks it.

1. Make an enum of your states.
2. Subclass `BaseState<TEnum>` for each state.
3. Create a machine, `Add` the states, call `TransitionTo`, and `Tick` it every frame.

`Enemy.cs`:

```csharp
using benjohnson.statemachine;
using UnityEngine;

public enum EnemyState { Idle, Alerted, Chase }

public class Enemy : MonoBehaviour
{
    public Transform player;

    private readonly StateMachine<EnemyState> machine = new();

    private void Awake()
    {
        machine.Add(new IdleState(this, machine));
        machine.Add(new AlertedState(this, machine));
        machine.Add(new ChaseState(this, machine));
        machine.TransitionTo(EnemyState.Idle);
    }

    private void Update() => machine.Tick();
}

public class IdleState : BaseState<EnemyState>
{
    private readonly Enemy enemy;

    public IdleState(Enemy enemy, StateMachine<EnemyState> machine)
        : base(EnemyState.Idle, machine) => this.enemy = enemy;

    public override void Enter() { }
    public override void Exit() { }

    public override void Update()
    {
        if (Vector3.Distance(enemy.transform.position, enemy.player.position) < 5f)
            ctx.TransitionTo(EnemyState.Alerted);
    }
}

// Delays are states: this one gives the enemy a half-second reaction time.
public class AlertedState : BaseState<EnemyState>
{
    private float timer;

    public AlertedState(Enemy enemy, StateMachine<EnemyState> machine)
        : base(EnemyState.Alerted, machine) { }

    public override void Enter() => timer = 0.5f;
    public override void Exit() { }

    public override void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f) ctx.TransitionTo(EnemyState.Chase);
    }
}

public class ChaseState : BaseState<EnemyState>
{
    private readonly Enemy enemy;

    public ChaseState(Enemy enemy, StateMachine<EnemyState> machine)
        : base(EnemyState.Chase, machine) => this.enemy = enemy;

    public override void Enter() { }
    public override void Exit() { }

    public override void Update()
    {
        enemy.transform.position = Vector3.MoveTowards(
            enemy.transform.position, enemy.player.position, 3f * Time.deltaTime);
    }
}
```

Attach `Enemy` to a GameObject and assign `player` in the Inspector.