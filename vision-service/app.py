import cv2
import numpy as np
from PIL import Image
from flask import Flask, jsonify, request
from flask_cors import CORS

from detection import detect_obj, model  

app = Flask(__name__)
CORS(app)

@app.post("/health")
def health():
    return jsonify({"status": "healthy"}), 200

@app.post("/detect")
def detect():
    image_file = request.files.get("image")
    if image_file is None:
        return jsonify({"error": "No image provided"}), 400

    response = detect_obj(image_file)
    return response


if __name__ == '__main__':
    app.run(host='0.0.0.0', port=5000, debug=True)