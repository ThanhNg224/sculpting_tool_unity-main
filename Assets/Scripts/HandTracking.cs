using System.Threading;
using UnityEngine;

public class HandTracking : MonoBehaviour
{
    public UDPReceive udpReceive;
    public GameObject[] handPoints;

    private readonly float[] coordinates = new float[HandLandmarkPacket.CoordinateCount];
    private string lastPacket;

    private void Update()
    {
        if (udpReceive == null || handPoints == null || handPoints.Length < HandLandmarkPacket.LandmarkCount)
            return;

        string packet = Volatile.Read(ref udpReceive.data);
        if (packet == lastPacket)
            return;

        lastPacket = packet;
        if (!HandLandmarkPacket.TryParse(packet, coordinates))
            return;

        // Only a whole, valid frame is applied. Keep the previous pose when
        // there is no sender or the newest packet is invalid.
        for (int i = 0; i < HandLandmarkPacket.LandmarkCount; i++)
        {
            if (handPoints[i] == null)
                continue;

            int offset = i * 3;
            handPoints[i].transform.localPosition = new Vector3(
                7f - coordinates[offset] / 100f,
                coordinates[offset + 1] / 100f,
                coordinates[offset + 2] / 100f
            );
        }
    }
}
