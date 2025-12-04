from flask import Flask, request, jsonify, send_file
import time
import uuid
import threading
import os
import shutil  # do kopiowania plików

app = Flask(__name__)

os.makedirs("outputs", exist_ok=True)
tasks = {}

# -----------------------------
# Fałszywa symulacja generowania
# -----------------------------
def simulate_generation(task_id):
    print(f"🔧 Dummy: symuluję generowanie dla {task_id}")

    time.sleep(3)  # udajemy generowanie przez kilka sekund

    # Ścieżka do gotowego pliku OBJ
    source_obj = os.path.join("objects", "cat_0.obj")
    if not os.path.exists(source_obj):
        print(f"❌ Plik {source_obj} nie istnieje!")
        tasks[task_id]["status"] = "error: brak pliku źródłowego"
        return

    # Kopiujemy plik do outputs z nazwą task_id
    filename = f"{task_id}.obj"
    path = os.path.join("outputs", filename)
    shutil.copyfile(source_obj, path)

    tasks[task_id]["status"] = "done"
    tasks[task_id]["path"] = path

    print(f"✅ Dummy: zakończone — {path}")

# -----------------------------
# POST /prompt
# -----------------------------
@app.route("/prompt", methods=["POST"])
def prompt():
    data = request.get_json()
    prompt_text = data.get("prompt", "")

    print(f"📨 Dummy: otrzymano prompt: {prompt_text}")

    task_id = str(uuid.uuid4())
    tasks[task_id] = {
        "status": "pending",
        "path": None
    }

    threading.Thread(target=simulate_generation, args=(task_id,), daemon=True).start()

    return jsonify({"task_id": task_id, "status": "started"})

# -----------------------------
# GET /status/<task_id>
# -----------------------------
@app.route("/status/<task_id>", methods=["GET"])
def status(task_id):
    task = tasks.get(task_id)
    if not task:
        return jsonify({"error": "Task not found"}), 404

    return jsonify({"status": task["status"]})

# -----------------------------
# GET /download/<task_id>
# -----------------------------
@app.route("/download/<task_id>", methods=["GET"])
def download(task_id):
    task = tasks.get(task_id)
    if not task or not task["path"]:
        return jsonify({"error": "Model not ready"}), 404

    return send_file(task["path"], as_attachment=True)

# -----------------------------
# Start serwera
# -----------------------------
if __name__ == "__main__":
    print("🌐 Dummy server działa na http://127.0.0.1:5000")
    app.run(host="0.0.0.0", port=5000, debug=False)
