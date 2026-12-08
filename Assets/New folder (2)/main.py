"""Send webcam hand landmarks to the local Unity sculpting prototype."""
import argparse
import json
import math
import socket


def encode_landmarks(landmarks, height):
    """Serialize the 21 landmark triples expected by the Unity receiver."""
    if len(landmarks) != 21:
        return None

    data = []
    for point in landmarks:
        if len(point) < 3:
            return None
        x, y, z = point[:3]
        if not all(isinstance(v, (int, float)) and math.isfinite(v) for v in (x, y, z)):
            return None
        data.extend((x, height - y, z))
    return json.dumps(data, allow_nan=False).encode('utf-8')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--camera', type=int, default=0, help='OpenCV camera index')
    args = parser.parse_args()

    try:
        import cv2
        from cvzone.HandTrackingModule import HandDetector
    except ImportError as error:
        parser.exit(1, f'Hand-tracking dependencies are not available: {error}\n')

    camera = cv2.VideoCapture(args.camera)
    try:
        if not camera.isOpened():
            parser.exit(1, f'Cannot open camera {args.camera}; check its index and permissions.\n')
        camera.set(cv2.CAP_PROP_FRAME_WIDTH, 1280)
        camera.set(cv2.CAP_PROP_FRAME_HEIGHT, 720)
        detector = HandDetector(detectionCon=0.8, maxHands=2)

        with socket.socket(socket.AF_INET, socket.SOCK_DGRAM) as sender:
            while True:
                success, frame = camera.read()
                if not success:
                    parser.exit(1, 'Cannot read a frame from the camera.\n')
                height = frame.shape[0]
                hands, frame = detector.findHands(frame)
                if hands:
                    packet = encode_landmarks(hands[0]['lmList'], height)
                    if packet is not None:
                        sender.sendto(packet, ('127.0.0.1', 5052))

                cv2.imshow('Hand tracking (Q or Esc to stop)', frame)
                if cv2.waitKey(1) & 0xFF in (ord('q'), 27):
                    break
    finally:
        camera.release()
        cv2.destroyAllWindows()


if __name__ == '__main__':
    main()
