using UnityEngine;
using System.Collections.Generic;

public class RoadMover : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] float moveSpeed = 15f;
    [SerializeField] List<Transform> roadSegments = new();

    void Start()
    {   
        for(int i = 0; i < roadSegments.Count; i++){
            Transform roadSegment = roadSegments[i];
            roadSegment.Translate(-Vector3.forward * moveSpeed * Time.deltaTime);
            if (roadSegment.position.z <= -156){
                roadSegments.RemoveAt(i);
                float lastSegmentsZ = roadSegments[roadSegments.Count - 1].position.z;
                roadSegment.position = new Vector3(roadSegment.position.x, roadSegment.position.y, lastSegmentsZ + 100);
                roadSegments.Add(roadSegment);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        for(int i = 0; i < roadSegments.Count; i++)
        {
            Transform roadSegment = roadSegments[i];
            roadSegment.Translate(-Vector3.forward * moveSpeed * Time.deltaTime);
            if (roadSegment.position.z <= -244){
                roadSegments.RemoveAt(i);
                float lastSegmentsZ = roadSegments[roadSegments.Count - 1].position.z;
                roadSegment.position = new Vector3(roadSegment.position.x, roadSegment.position.y, lastSegmentsZ + 300);
                roadSegments.Add(roadSegment);

            }
        }
    }
}
