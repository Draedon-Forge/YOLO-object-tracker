from flask import Flask, jsonify, request
from flask_cors import CORS

app = Flask(__name__)

CORS(app)

@app.post("/detect")
def detect():
    image = request.files.get("image")
    if image is None:
        return jsonify({"error": "No image provided"}), 400

    detections = [{"label": "person", "confidence": 0.98, "bbox": [100, 150, 200, 300]}]

    return jsonify({"detections": detections})




if __name__ == '__main__':
  app.run(host='0.0.0.0', port=5000, debug=True)