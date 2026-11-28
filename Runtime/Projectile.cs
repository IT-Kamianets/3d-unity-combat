using UnityEngine;

namespace ITKamianets.Engine.Combat
{
	/// <summary>
	/// Something that flies in a straight line and hurts the first enemy it meets: an arrow, a fireball. It
	/// flies through its own team and the dead, and is gone when it hits an enemy, hits the world or has flown
	/// its full range. The shape it is drawn with is up to the game.
	/// </summary>
	public sealed class Projectile : MonoBehaviour
	{
		public float Speed = 18f;
		public float Range = 25f;
		public float Radius = 0.25f;
		public int Team;
		public DamageInfo Damage;
		public LayerMask Mask = ~0;

		/// <summary>Raised when the projectile hurts someone (before it is destroyed).</summary>
		public event System.Action<Projectile, Health> Hit;

		Vector3 _direction;
		float _travelled;

		// One material per colour for the default sphere, shared by every projectile, instead of a new one each launch.
		static readonly System.Collections.Generic.Dictionary<Color, Material> Materials = new System.Collections.Generic.Dictionary<Color, Material>();
		static readonly RaycastHit[] Hits = new RaycastHit[32];
		static readonly System.Comparison<RaycastHit> ByDistance = (a, b) => a.distance.CompareTo(b.distance);

		public static Material MaterialFor(Color colour)
		{
			if (Materials.TryGetValue(colour, out var material) && material != null) return material;
			var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
			material = new Material(shader) { name = "Projectile" };
			material.SetColor("_BaseColor", colour);
			material.color = colour;
			Materials[colour] = material;
			return material;
		}

		/// <summary>Where a cast hit landed. A cast that starts inside a collider reports no point, so use the closest one.</summary>
		internal static Vector3 HitPoint(in RaycastHit hit, Vector3 from)
		{
			if (hit.distance > 0f || hit.point != Vector3.zero) return hit.point;
			return hit.collider != null ? hit.collider.ClosestPoint(from) : from;
		}

		/// <summary>
		/// Starts a projectile at <paramref name="origin"/> flying along <paramref name="direction"/>. If
		/// <paramref name="visual"/> is null, a small sphere of <paramref name="colour"/> is used.
		/// </summary>
		public static Projectile Launch(Vector3 origin, Vector3 direction, float speed, float range, float radius, int team, in DamageInfo damage, Color colour, GameObject visual = null)
		{
			var go = visual != null ? visual : GameObject.CreatePrimitive(PrimitiveType.Sphere);
			go.name = "Projectile";
			var collider = go.GetComponent<Collider>();
			if (collider != null) Object.Destroy(collider);
			if (visual == null)
			{
				go.transform.localScale = Vector3.one * radius * 2f;
				go.GetComponent<Renderer>().sharedMaterial = MaterialFor(colour);
			}

			go.transform.position = origin;
			go.transform.rotation = Quaternion.LookRotation(direction);
			var projectile = go.AddComponent<Projectile>();
			projectile.Speed = speed;
			projectile.Range = range;
			projectile.Radius = radius;
			projectile.Team = team;
			projectile.Damage = damage;
			projectile._direction = direction.normalized;
			return projectile;
		}

		void Update()
		{
			var step = Speed * Time.deltaTime;
			if (step <= 0f) return;

			// Look ahead along this frame's path; stop at the first enemy or at the world.
			var from = transform.position;
			var count = Physics.SphereCastNonAlloc(from, Radius, _direction, Hits, step, Mask, QueryTriggerInteraction.Ignore);
			System.Array.Sort(Hits, 0, count, Comparer.Instance);
			for (var i = 0; i < count; i++)
			{
				var hit = Hits[i];
				if (hit.collider == null) continue;
				var health = hit.collider.GetComponentInParent<Health>();
				if (health != null)
				{
					if (health.Team == Team || !health.IsAlive) continue; // flies through friends and the fallen
					var info = Damage;
					info.Point = HitPoint(hit, from);
					health.ApplyDamage(info);
					Hit?.Invoke(this, health);
				}
				Destroy(gameObject);
				return;
			}

			transform.position += _direction * step;
			_travelled += step;
			if (_travelled >= Range) Destroy(gameObject);
		}

		sealed class Comparer : System.Collections.Generic.IComparer<RaycastHit>
		{
			public static readonly Comparer Instance = new Comparer();
			public int Compare(RaycastHit a, RaycastHit b) => ByDistance(a, b);
		}
	}
}
