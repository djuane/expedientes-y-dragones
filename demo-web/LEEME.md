# Demo web para probar con colegas

`index.html` es una versión del modo investigar y litigar que se juega en el navegador del celular, sin instalar nada.
Sirve para la compuerta del documento de proyecto: medir con colegas si el juego atrapa antes de invertir más en arte.

- Los casos salen de la misma lógica del juego (`logica/.../Investigacion`): `exportar/` los pasa a JSON.
- Al terminar un caso hay tres preguntas (cuánto atrapa, si jugaría otro caso, qué confundió) y un botón para copiar el resultado y enviarlo por chat.
- No tiene las preguntas jurídicas del banco (la jueza no pide fundamento) ni el modo combate.

Regenerar después de cambiar un caso: `python3 demo-web/construir.py` (necesita dotnet y Pillow).
