"""Arma demo-web/index.html: exporta los casos desde la lógica del juego e incrusta retratos y escenas.
Uso: python3 demo-web/construir.py   (necesita dotnet y Pillow)."""
import base64, io, json, os, subprocess, sys
from PIL import Image

aqui = os.path.dirname(os.path.abspath(__file__))
arte = os.path.join(aqui, "..", "cliente-unity", "Assets", "Resources", "arte")
casos_json = os.path.join(aqui, "casos.json")
subprocess.run(["dotnet", "run", "--project", os.path.join(aqui, "exportar"), "--", casos_json], check=True)

def uri(nombre, lado, calidad, rgb=False):
    im = Image.open(os.path.join(arte, nombre + ".png"))
    im = im.convert("RGB" if rgb else "RGBA")
    im.thumbnail((lado, lado))
    b = io.BytesIO(); im.save(b, "WEBP", quality=calidad)
    return "data:image/webp;base64," + base64.b64encode(b.getvalue()).decode()

retratos = ["gonzabio", "lion", "valdivia", "cliente", "eusebio", "rosita", "tramitador", "usuario", "coimero", "mendoza", "narrador"]
escenas = ["escena-audiencia", "fondo-mesa", "escena-pasillo", "escena-tramite", "escena-cafeteria", "escena-libreria", "fondo-contrataciones"]
imagenes = {k: uri(k, 144, 80) for k in retratos}
imagenes.update({k: uri(k, 640, 62, rgb=True) for k in escenas})

html = open(os.path.join(aqui, "plantilla.html"), encoding="utf-8").read()
html = html.replace("__CASOS__", open(casos_json, encoding="utf-8").read()).replace("__ARTE__", json.dumps(imagenes))
open(os.path.join(aqui, "index.html"), "w", encoding="utf-8").write(html)
os.remove(casos_json)
print("demo-web/index.html:", len(html) // 1024, "KB")
