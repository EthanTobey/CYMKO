using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// This is an exmaple template off some useful stuff that a controller for hte segments could store. This can be used as a base to build off of
/// or scrapped entirely, I just thought I could providee some direction bc I saw it in the meeting notes :)
/// </summary>
public class Boss2SegmentController : MonoBehaviour
{
    [SerializeField] private Boss2Segment[] _segments;

    private List<Boss2Segment> _aliveSegments;

    public Boss2Segment[] Segments { get { return _segments; } }

    void Start() { _aliveSegments = new List<Boss2Segment>(_segments); }

    // this could run a coroutine every x milliseconds that updates the position and checks for the destruction of all the segments
    void Update()
    {

    }

    /// <summary>
    /// used for updating the positions of each segment. I was thinking as a base to build off of you could put the ith segment
    /// at the midpoint of the i+1th segment's position and rotate it 0.5 of the rotation as the i+1th segment relative to the ith segment.
    /// </summary>
    public void UpdateSegmentPositions()
    {

    }

    // check tht can be used for tracking the destruction of all the segmetns
    public bool AreAllSegmentsDestroyed()
    {
        return false;
    }

    // used for popping off the segment when IsDestroyed for hte segment is met
    public void RemoveSegment()
    {

    }
}
