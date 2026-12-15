# Demo web para probar con colegas

- `index.html`: **persecución** (modo principal desde v0.15). Se sigue a un prófugo de la Cofradía del Folio Perdido por ciudades del Perú. Trae 50 casos generados por la lógica del juego (10 por rango) y guarda en el navegador las capturas y el rango.
- `audiencias.html`: el modo anterior, investigar y litigar (tres casos con audiencia).
- Las dos se juegan en el navegador del celular, sin instalar nada, y terminan con preguntas rápidas y un botón para copiar el resultado y enviarlo por chat. Sirven para la compuerta del documento de proyecto: medir con colegas si el juego atrapa antes de invertir más en arte.
- Los casos salen de la misma lógica del juego (`logica/.../Persecucion` y `logica/.../Investigacion`): `exportar/` los pasa a JSON.

Regenerar después de cambiar un caso o el catálogo: `python3 demo-web/construir.py` (necesita dotnet y Pillow).
