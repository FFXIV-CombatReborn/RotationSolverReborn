using System.Collections;

namespace RotationSolver.Engine.Data;

/// <summary>
/// A class to delay the object list checking.
/// </summary>
/// <typeparam name="T">The type of objects in the list.</typeparam>
/// <remarks>
/// Initializes a new instance of the <see cref="ObjectListDelay{T}"/> class.
/// </remarks>
/// <param name="getRange">The function to get the range of delay times.</param>
public class ObjectListDelay<T>(Func<(float min, float max)> getRange) : IEnumerable<T> where T : IGameObject
{
	private List<T> _list = [];
	private List<T> _next = [];
	private readonly List<ulong> _stale = [];
	private readonly Func<(float min, float max)> _getRange = getRange;
	private readonly Dictionary<ulong, long> _revealTime = [];
	private readonly Dictionary<ulong, long> _lastSeen = [];
	private const long StaleGracePeriodMs = 2000;

	/// <summary>
	/// Initializes a new instance of the <see cref="ObjectListDelay{T}"/> class.
	/// </summary>
	/// <param name="getRange">The function to get the range of delay times as a <see cref="Vector2"/>.</param>
	public ObjectListDelay(Func<Vector2> getRange)
		: this(() =>
		{
			var vec = getRange();
			return (vec.X, vec.Y);
		})
	{
	}

	/// <summary>
	/// Delays the list of objects.
	/// </summary>
	/// <param name="originData">The original list of objects.</param>
	public void Delay(IEnumerable<T> originData)
	{
		if (originData is ICollection<T> { Count: 0 } && _lastSeen.Count == 0)
		{
			_list.Clear();
			return;
		}

		_next.Clear();
		var now = Environment.TickCount64;

		foreach (var item in originData)
		{
			var id = item.GameObjectId;
			_lastSeen[id] = now;

			if (!_revealTime.TryGetValue(id, out var time))
			{
				(var min, var max) = _getRange();
				var delaySecond = min + ((float)Random.Shared.NextDouble() * (max - min));
				time = now + (long)(delaySecond * 1000f);
				_revealTime[id] = time;
			}

			if (now >= time)
			{
				_next.Add(item);
			}
		}

		if (_lastSeen.Count > 0)
		{
			_stale.Clear();
			foreach (var kvp in _lastSeen)
			{
				if (now - kvp.Value > StaleGracePeriodMs)
				{
					_stale.Add(kvp.Key);
				}
			}

			for (var i = 0; i < _stale.Count; i++)
			{
				var id = _stale[i];
				_lastSeen.Remove(id);
				_revealTime.Remove(id);
			}
		}

		(_list, _next) = (_next, _list);
	}

	/// <summary>
	/// Returns an enumerator that iterates through the collection.
	/// </summary>
	/// <returns>An enumerator that can be used to iterate through the collection.</returns>
	public IEnumerator<T> GetEnumerator()
	{
		return _list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _list.GetEnumerator();
	}
}