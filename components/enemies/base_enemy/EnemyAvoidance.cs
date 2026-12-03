using Godot;
using Godot.Collections;
using StatIdent = StatsComponent.StatIdent;

[GlobalClass]
public partial class EnemyAvoidance : Resource {
	private readonly BaseEnemy _enemy;
	private Vector3? _currentTarget;
	private float _originalTargetDesiredDistance;

	public EnemyAvoidance() {
	}

	public EnemyAvoidance(BaseEnemy enemy) {
		_enemy = enemy;
	}

	public void InitAvoidance() {
		_originalTargetDesiredDistance = _enemy.NavigationAgent.TargetDesiredDistance;
	}

	public void PerformAvoidance() {
		float minDistance = _enemy.Stats.GetBaseValue(StatIdent.MinDistanceFromTarget);
		Array<Node> neighbours = GetDefaultNeighbours();
		Array<Vector3> neighbourPositions = BuildNeighbours(neighbours);
		Vector3 separation = Utils.GetSeparationDirection(
			_enemy.GlobalPosition,
			neighbourPositions,
			minDistance
		);

		if (separation != Vector3.Zero) {
			Vector3 safePoint = GetRandomReachablePointInDirection(separation * minDistance);
			_currentTarget = safePoint;
			_enemy.SetNavigationTargetPosition(safePoint);
		}

		if (_currentTarget != null && !Move()) {
			_currentTarget = null;
		}
	}

	public Vector3 GetRandomReachablePointInDirection(Vector3 direction) {
		if (!_enemy.NavMapReady) {
			return _enemy.GlobalPosition;
		}

		Rid navMap = _enemy.NavMap;
		Vector3 origin = _enemy.GlobalPosition;
		Vector3 finalDirection = origin + direction;

		Vector3 point = NavigationServer3D.MapGetClosestPoint(navMap, finalDirection);
		Vector3[] path = NavigationServer3D.MapGetPath(navMap, origin, point, true);

		if (path.Length < 2) {
			return origin;
		}

		return point;
	}

	private bool Move() {
		var avoidanceSpeed = _enemy.Stats.GetBaseValue(StatIdent.AvoidanceSpeed);
		_enemy.NavigationAgent.TargetDesiredDistance = 0.5f;
		_enemy.Stats.SetBaseStatValue(StatIdent.AvoidanceSpeed, avoidanceSpeed);
		bool retVal = _enemy.MoveTowardsTarget();
		_enemy.NavigationAgent.TargetDesiredDistance = _originalTargetDesiredDistance;
		return retVal;
	}

	private Array<Node> GetDefaultNeighbours() {
		float minDistance = _enemy.Stats.GetBaseValue(StatIdent.MinDistanceFromTarget);
		Array<Node> neighbours = Utils.GetInRangeFromGroup(_enemy, "enemy", minDistance);

		if (_enemy.GetPlayerDistance() < minDistance) {
			neighbours.Add(_enemy.Player);
		}

		return neighbours;
	}

	private static Array<Vector3> BuildNeighbours(Array<Node> othersInProximity) {
		var neighbours = new Array<Vector3>();
		foreach (Node n in othersInProximity) {
			if (n is Node3D node3D) {
				neighbours.Add(node3D.GlobalPosition);
			}
		}

		return neighbours;
	}
}
