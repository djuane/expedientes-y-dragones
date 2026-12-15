# Modo persecución (v0.15)

Un integrante de la Cofradía del Folio Perdido se roba algo del juzgado y huye por ciudades del Perú.
El estudio pregunta en tres sitios por ciudad, deduce el siguiente destino por las pistas, junta rasgos
para la orden de captura y lo alcanza antes de que venza el plazo.

- `Catalogo.cs`: ciudades (con coordenadas aproximadas, postal y pistas), sitios, rasgos, sospechosos, botines y rangos.
- `Generador.cs`: arma un caso a partir de una semilla y un rango. La misma semilla da siempre el mismo caso.
- `PartidaDePersecucion.cs`: las reglas (reloj, noche, viajes, registro, orden, consejos de Lion, finales).
- Pruebas: `logica/Expedientia.Logica.Pruebas/PersecucionPruebas.cs`. Balance: `herramientas/simular-persecucion`.

## Antes de publicar

- **Las pistas de las ciudades son de cultura general y están por verificar** una por una (nombres de sitios, comidas, fiestas y apodos de ciudades). No son contenido jurídico; aun así, conviene que una persona de cada región o una fuente oficial de turismo las confirme.
- Las coordenadas son aproximadas y solo sirven para calcular horas de viaje de juego (2 horas de embarque más 1 por cada 180 km en línea recta), no son tiempos reales.
- Los sospechosos, el estudio, la Cofradía y los botines son de ficción. No usar nombres de personas reales.
- Algunos sospechosos comparten retrato con personajes de la trama: falta dibujar 12 retratos propios.
