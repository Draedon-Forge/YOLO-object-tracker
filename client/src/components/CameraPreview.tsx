import { useEffect, useRef, useState } from "react";
import { detectObjects } from "../api/axios";

type Detection = {
    bbox: [number, number, number, number];
    confidence: number;
    label: string;
};

export default function CameraPreview() {
    const videoRef = useRef<HTMLVideoElement>(null);
    const canvasRef = useRef<HTMLCanvasElement>(null);
    const overlayRef = useRef<HTMLCanvasElement>(null);

    const [detections, setDetections] = useState<Detection[]>([]);

    useEffect(() => {
        const canvas = overlayRef.current;
        const video = videoRef.current;

        if (!canvas || !video) return;

        const drawDetections = () => {
            if (
                video.videoWidth === 0 ||
                video.videoHeight === 0
            ) {
                return;
            }

            canvas.width = video.videoWidth;
            canvas.height = video.videoHeight;

            const ctx = canvas.getContext("2d");

            if (!ctx) return;

            ctx.clearRect(
                0,
                0,
                canvas.width,
                canvas.height
            );

            detections.forEach((detection) => {
                const [x, y, width, height] =
                    detection.bbox;

                ctx.strokeStyle = "red";
                ctx.lineWidth = 3;

                ctx.strokeRect(
                    x,
                    y,
                    width,
                    height
                );

                ctx.fillStyle = "red";
                ctx.font = "20px Arial";

                ctx.fillText(
                    `${(detection.confidence * 100).toFixed(1)}%   ${detection.label}`,
                    x,
                    Math.max(y - 5, 20)
                );
            });
        };

        drawDetections();
    }, [detections]);

    useEffect(() => {
        let stream: MediaStream | undefined;
        let animationId: number;
        let frameCount = 0;
        let processing = false;

        async function startCamera() {
            try {
                stream =
                    await navigator.mediaDevices.getUserMedia({
                        video: {
                            facingMode: "user",
                        },
                        audio: false,
                    });

                const video = videoRef.current;

                if (!video) return;

                video.srcObject = stream;

                video.onloadedmetadata = () => {
                    video.play();

                    animationId =
                        requestAnimationFrame(processFrame);
                };
            } catch (err) {
                console.error(
                    "Nie udało się uruchomić kamery:",
                    err
                );
            }
        }

        async function processFrame() {
            frameCount++;

            if (
                frameCount % 10 === 0 &&
                !processing
            ) {
                await captureFrame();
            }

            animationId =
                requestAnimationFrame(processFrame);
        }

        async function captureFrame() {
            const video = videoRef.current;
            const canvas = canvasRef.current;

            if (!video || !canvas) return;

            if (
                video.videoWidth === 0 ||
                video.videoHeight === 0
            ) {
                return;
            }

            processing = true;

            try {
                canvas.width = video.videoWidth;
                canvas.height = video.videoHeight;

                const context =
                    canvas.getContext("2d");

                if (!context) return;

                context.drawImage(
                    video,
                    0,
                    0,
                    canvas.width,
                    canvas.height
                );

                const blob =
                    await new Promise<Blob | null>(
                        (resolve) => {
                            canvas.toBlob(
                                (blob) => resolve(blob),
                                "image/jpeg",
                                0.8
                            );
                        }
                    );

                if (!blob) return;

                const result =
                    await detectObjects(blob);

                console.log("Wynik:", result);

                setDetections(
                    result.detections ?? []
                );
            } catch (err) {
                console.error(
                    "Błąd podczas wysyłania klatki:",
                    err
                );
            } finally {
                processing = false;
            }
        }

        startCamera();

        return () => {
            cancelAnimationFrame(animationId);

            stream?.getTracks().forEach(
                (track) => track.stop()
            );
        };
    }, []);

    return (
        <div
            style={{
                position: "relative",
                width: "100%",
                maxWidth: 1000,
            }}
        >
            <video
                ref={videoRef}
                autoPlay
                playsInline
                muted
                style={{
                    display: "block",
                    width: "100%",
                }}
            />

            <canvas
                ref={overlayRef}
                style={{
                    position: "absolute",
                    top: 0,
                    left: 0,
                    width: "100%",
                    height: "100%",
                    pointerEvents: "none",
                }}
            />

            <canvas
                ref={canvasRef}
                style={{
                    display: "none",
                }}
            />
        </div>
    );
}