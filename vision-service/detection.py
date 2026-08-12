from ultralytics import YOLO
import cv2
import numpy as np
from PIL import Image
from flask import Flask, jsonify, request
from flask_cors import CORS
model = YOLO("yolov8n.pt")

def detect_obj(image_file):
    try:
        imageRes = Image.open(image_file.stream)

        results = model(imageRes)

        detections = []
        for r in results:
            boxes = r.boxes
            for box in boxes:
                coords = box.xyxy[0].tolist() 
                conf = float(box.conf[0])
                cls = int(box.cls[0])
                label = model.names[cls]

                detections.append({
                    "label": label,
                    "confidence": round(conf, 2),
                    "bbox": [round(c, 2) for c in coords]
                })

        return jsonify({"detections": detections})

    except Exception as e:
        print(f"Błąd podczas detekcji: {e}")
        return jsonify({"error": str(e)}), 500
