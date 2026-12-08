using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

internal static class Program
{
    private static void Require(bool check, string name)
    {
        if (!check)
            throw new InvalidOperationException(name);
    }

    private static void CheckTrackingUpdates(string validPacket)
    {
        var receiver = new UDPReceive();
        var tracking = new HandTracking
        {
            udpReceive = receiver,
            handPoints = Enumerable.Range(0, HandLandmarkPacket.LandmarkCount)
                .Select(_ => new GameObject()).ToArray()
        };
        var update = typeof(HandTracking).GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic);
        var transform = tracking.handPoints[0].transform;

        update.Invoke(tracking, null);
        Require(transform.localPosition.x == 0, "No sender leaves pose untouched");

        receiver.data = validPacket;
        update.Invoke(tracking, null);
        Require(
            transform.localPosition.x == 6.875f &&
            Math.Abs(transform.localPosition.y - 6.86f) < 0.0001f &&
            transform.localPosition.z == -0.05f,
            "A complete frame applies the existing Unity coordinate transform");

        receiver.data = validPacket.Replace("12.5", "NaN");
        update.Invoke(tracking, null);
        Require(transform.localPosition.x == 6.875f, "Invalid frame keeps the last pose");

        tracking.handPoints[1] = null;
        receiver.data = validPacket.Replace("12.5", "25");
        update.Invoke(tracking, null);
        Require(transform.localPosition.x == 6.75f, "Missing landmark objects are skipped");
    }

    private static void Main(string[] args)
    {
        float[] parsed = new float[HandLandmarkPacket.CoordinateCount];
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("vi-VN");
        string senderPacket = File.ReadAllText(args[0]);
        Require(HandLandmarkPacket.TryParse(senderPacket, parsed), "Accept Python sender packet");
        for (int i = 0; i < HandLandmarkPacket.LandmarkCount; i++)
        {
            Require(parsed[i * 3] == 12.5f && parsed[i * 3 + 1] == 686f &&
                    parsed[i * 3 + 2] == -5f, "Parse complete XYZ frame under vi-VN");
        }

        Require(!HandLandmarkPacket.TryParse(null, parsed), "Reject missing frame");
        Require(!HandLandmarkPacket.TryParse("[1, 2, 3]", parsed), "Reject short frame");
        Require(!HandLandmarkPacket.TryParse(senderPacket.Replace("12.5", "null"), parsed),
            "Reject missing coordinates");
        Require(!HandLandmarkPacket.TryParse(senderPacket.Replace("12.5", "NaN"), parsed),
            "Reject nonfinite coordinates");
        Require(!HandLandmarkPacket.TryParse(senderPacket.Replace("12.5", "1e99"), parsed),
            "Reject float overflow");
        Require(!HandLandmarkPacket.TryParse(new string(' ', 4097) + senderPacket, parsed),
            "Reject invalid packet size");
        string wrongShape = "[" + string.Join(",", Enumerable.Repeat("0", 64)) + "]";
        Require(!HandLandmarkPacket.TryParse(wrongShape, parsed), "Reject extra coordinates");
        CheckTrackingUpdates(senderPacket);
        Console.WriteLine("Hand landmark receiver: 8 packet cases and 4 tracking transitions passed.");
    }
}
