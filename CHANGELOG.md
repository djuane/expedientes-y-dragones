# Cambios

## v0.15.0 (15/12/2026)
**El juego pasa a ser una persecución de pistas por el Perú** (género de detectives que siguen a un prófugo de ciudad en ciudad). Es el modo principal: ¡JUGAR YA! empieza una persecución. Los casos de audiencia (v0.13-v0.14) siguen en el botón «Audiencias» y el combate, en «Combate».

- **La historia:** un integrante de la Cofradía del Folio Perdido (banda de ficción, 12 sospechosos con nombre, apodo y cinco rasgos) se roba algo del juzgado: el sello de la Mesa de Partes, la llave del Archivo Central, la toga de la Doctora Valdivia… y huye por el país. Gonzabio, Lion y la jueza Valdivia acompañan.
- **Cómo se juega:** en cada ciudad hay tres sitios (Mesa de Partes, notaría, terminal, mercado, comisaría, biblioteca del Colegio de Abogados…). Preguntar cuesta 2 horas. Los testigos describen la siguiente ciudad sin nombrarla («quería ver el volcán Misti») y a veces delatan un rasgo del prófugo («se fue colgado de la puerta de una combi»). Se elige entre cuatro destinos; en uno equivocado nadie lo vio y solo queda volver. Con los rasgos se llena el **Registro**: cuando queda un solo sospechoso, la jueza firma la **orden de captura** (1 hora). En la última ciudad el prófugo está escondido en uno de los sitios: sin orden, o con la de otro, se escapa. De 22:00 a 7:00 se duerme. Lion descarta dos destinos equivocados (2 veces por caso de practicante, 1 después).
- **17 ciudades del Perú** con postal y 4 pistas de cultura general cada una (geografía, sitios y comidas conocidas; no hay pistas de derecho). Horas de viaje según la distancia.
- **Casos generados:** el Generador arma cada caso con una semilla (prófugo, botín, ruta, testigos, rasgos justos para identificarlo y plazo). El plazo alcanza para la ruta perfecta más los desvíos que perdona el rango, calculado en el peor momento posible para pedir la orden.
- **Rangos:** Practicante (4 ciudades, perdona 2 viajes equivocados), Asistente legal (5, 1), Asociado (6, 1), Asociado sénior (7, 1) y Socio (8, ninguno). Se sube con 2, 5, 9 y 14 capturas.
- **Simulador** (`herramientas/simular-persecucion`, 2,000 casos por rango): el jugador atento (acierta el 85 % de los destinos) captura al 99 % como practicante, 88 % como asociado y 43 % como socio; el experto, 100 % a 87 %; el novato, 79 % a 13 %.
- **Demo web:** `demo-web/index.html` ahora es la persecución (50 casos, 10 por rango, con mapa de puntos, registro con retratos, libreta y encuesta final). La demo anterior queda en `demo-web/audiencias.html`.
- **Unity:** pantalla nueva `Controlador.Persecucion.cs` (ciudad, sitios, viajes con mapa, registro, libreta, final con ascenso) y menú con el rango del estudio. Compila en el chequeo sin Unity; falta probarla en el editor y en el celular.
- 179 pruebas de lógica (20 nuevas: 1,500 casos generados por rango ganables, desvío perdonado, plazo, orden equivocada, partidas al azar) y 9 del servidor.

## v0.14.3 (13/12/2026)
- **Partidas al azar contra el motor:** una prueba juega 2,000 partidas por caso con acciones aleatorias, incluidas las que no se permiten en ese momento, y comprueba que nunca haya horas, credibilidad o pistas fuera de rango, que una acción rechazada no cambie nada y que la sentencia cuente bien los casos ganados. No apareció ningún error.
- **Primera partida:** en el caso 1, una nota explica cómo investigar (tocar un lugar y luego una acción; cada acción cuesta horas) hasta la primera diligencia, y otra explica la audiencia (recorrer frases, repreguntar gratis, presentar cuando algo choque) hasta el primer intento. En Unity, la de la investigación.
- **Demo con teclado:** las capas se abren con el foco en su primer botón, Escape las cierra y las flechas recorren las frases de la audiencia.
- 159 pruebas de lógica (3 nuevas) y 9 del servidor.

## v0.14.2 (12/12/2026)
- **La teoría del caso ya no se adivina sola:** antes, en cada hueco la respuesta correcta era la única palabra que aparecía al descubrir una prueba, así que bastaba elegir «la nueva». Ahora cada hueco tiene al menos dos palabras que se desbloquean (con pistas verdaderas pero que no responden ese hueco, como la hora de la caída del sistema o la fecha que figura en la cédula), y con todo descubierto hay tres o cuatro opciones por hueco. Dos pruebas automáticas nuevas lo vigilan.
- Textos: la vecina del caso 2 viaja «a la sierra» (antes decía Arequipa, que no encaja con un país inventado) y la jueza del caso 3 ya no cita el vademécum.
- Unity: con más de 7 pruebas, el expediente se muestra en dos columnas para que las descripciones no se achiquen hasta ser ilegibles (los casos 2 y 3 tienen hasta 12).
- Demo web: probado el camino de derrota y reintento (reinicia el reloj, no guarda estrellas y el caso 2 sigue cerrado).
- 156 pruebas de lógica y 9 del servidor.

## v0.14.1 (11/12/2026)
Ajustes que salieron de probar con jugadores simulados y en celulares emulados.

- **Simulador de jugadores** (`herramientas/simular-investigacion`): juega miles de partidas por caso con tres perfiles (novato que hace todo al azar, atento que sigue algunas pistas y descarta lo que ya falló, experto). Antes de los ajustes, el jugador atento ganaba el caso 1 solo el 28 % de las veces y llegaba a la audiencia con todas las pruebas el 37 %; el caso 2, 33 % y 45 %.
- **Lion en la audiencia:** puede gastar una de sus 3 pistas del caso en señalar la frase que no cuadra (no dice con qué prueba se rompe). Así las pistas obligan a elegir: gastarlas investigando o guardarlas para el juicio.
- **Aviso antes del escrito:** Lion dice cuántas pruebas importantes faltan (no cuáles), para decidir si seguir investigando.
- **Plazos más amables al empezar:** el caso 1 empieza a las 7 a. m. (10 horas) y el caso 2 tiene la audiencia a las 6 p. m. (11 horas).
- Resultado (5,000 partidas por caso, jugador atento): caso 1 74 %, caso 2 74 %, caso 3 75 % de casos ganados, todos llegan a la audiencia con las pruebas; 3 estrellas solo el 7 %. El experto gana siempre con 3 estrellas; el novato que presenta al azar pierde siempre.
- Demo web: los mismos cambios, y en pantallas chicas (iPhone SE) la escena se achica y los lugares van en dos columnas para que las acciones se vean sin desplazar. Probada en iPhone SE, Pixel 5, Galaxy S9+ e iPad Mini, sin errores.
- 150 pruebas de lógica (3 nuevas) y 9 del servidor.

## v0.14.0 (11/12/2026)
El modo investigar y litigar pasa de un caso a tres, y se le suma la deducción.

- **Teoría del caso** (idea tomada de los juegos de deducción por huecos): antes de la audiencia, el estudio completa un relato con huecos («El cliente presentó la apelación el viernes a las ___»). Solo aparecen las palabras que ya descubrió. Comprobar la teoría cuesta 1 hora, así que adivinar sale caro, y el juego solo dice si está bien, si tiene uno o dos errores o si tiene más. Si está completa, el estudio entra con una **objeción preparada**: el primer error de la audiencia no cuesta credibilidad (salvo los papeles del Coimero).
- **Vademécum** en el expediente: las reglas de ficción de Expedientia que hacen falta para razonar el caso (horarios, plazos, adendas). El caso 2 exige contar días hábiles con un feriado judicial.
- **Caso 2 «El plazo en llamas»**: una cédula dejada en la casa equivocada y anotada como recibida por una esposa que no existe. 8 lugares, 12 pruebas y pistas, 5 testimonios del notificador. Empieza a las 7 a. m. (10 horas).
- **Caso 3 «La buena pro imposible»**: una panadería descalificada por una adenda publicada a las 23:58 del viernes, con un requisito que solo cumple el compadre del presidente del comité. 7 lugares, 9 pruebas y pistas, 5 testimonios del Ing. Salcedo. Los tres casos llevan al Archivo Central, que abre el Acto 2.
- **Rangos del estudio** por casos ganados: Practicante, Asociado junior (1), Asociado (3), Asociado senior (6) y Socio (10). Se ven en el menú y en la sentencia con lo que falta para el siguiente.
- **Avance entre casos**: cada caso se abre al ganar el anterior; ¡JUGAR YA! lleva al siguiente caso por ganar; nueva pantalla «Casos» con las mejores estrellas de cada uno; la sentencia ofrece «CASO 2 ▶».
- La hora de la audiencia se calcula según el caso.
- El caso se valida al cargarse: toda prueba que rompe un testimonio sale de una acción clave (así Lion la puede señalar), y cada respuesta de la teoría se puede conseguir.
- **Demo web para probar con colegas** (`demo-web/`): los tres casos en el navegador del celular, sin instalar nada, generada desde la misma lógica. Al final, tres preguntas y un botón que copia el resultado para enviarlo por chat (estrellas, errores, minutos, pistas usadas, cuánto atrapa y si jugaría otro caso).
- 147 pruebas de lógica (19 nuevas: los tres casos se ganan con 3 estrellas, la teoría cabe en el plazo, las palabras aparecen al descubrirlas, la objeción preparada y los rangos) y 9 del servidor.

## v0.13.0 (12/11/2026)
Nuevo modo principal: **investigar y litigar**. El combate por turnos queda como «Modo combate».

- **Investigación con plazo:** el caso empieza a las 8 de la mañana y la audiencia es a las 5. Cada diligencia cuesta una hora. Se recorren lugares (el estudio, la casa del cliente, Mesa de Partes, el sótano de soporte técnico, el pasillo del juzgado) y se abren otros con lo que se descubre (la tintorería, la oficina del jefe). Algunos caminos no llevan a nada y solo cuestan tiempo.
- **Pruebas y pistas:** cada hallazgo aparece como una carta que va al expediente. Las pistas abren lugares o conversaciones; las pruebas se presentan en la audiencia. Lion da hasta tres pistas por caso.
- **El atajo del Coimero:** vende una «constancia agilizada». Presentarla en la audiencia cuesta dos puntos de credibilidad y suma al expediente disciplinario.
- **El escrito:** antes de la audiencia se elige qué se le pide al juzgado. Pedir algo equivocado no pierde el caso, pero resta un punto de credibilidad.
- **La audiencia:** el testigo declara frase por frase. Se puede repreguntar gratis o presentar una prueba contra una frase. La prueba justa en la frase justa rompe el testimonio («¡CONTRADICCIÓN!»); la equivocada cuesta credibilidad («¡NO HA LUGAR!»). Sin credibilidad, el caso es improcedente. Entre un testimonio y otro, la jueza puede pedir el fundamento con una prueba jurídica del banco (solo preguntas verificadas, o borradores si se activan); acertar devuelve credibilidad.
- **Sentencia con estrellas:** de 1 a 3 según los errores, con honorarios y experiencia para el estudio.
- **Caso 1 reescrito como misterio:** «El escrito fantasma». 7 lugares, 10 pruebas y pistas, 3 pretensiones y 5 testimonios del Lic. Bermúdez, jefe de Mesa de Partes. Gonzabio y Lion acompañan todo el caso, y el final abre la pista del Archivo Central. Los horarios y reglamentos son de ficción de la República de Expedientia.
- El botón ¡JUGAR YA! y la primera apertura del juego llevan a este modo.
- 11 pruebas nuevas del modo (137 en total: 128 de lógica y 9 del servidor). El caso se valida al cargarse: cada testimonio tiene una sola contradicción y las pruebas clave caben en el plazo.

## v0.12.0 (12/11/2026)
Jugabilidad: más enganche desde el primer minuto.

- **Directo al combate:** la primera vez que se abre el juego empieza una partida sin pasar por menús. El botón principal del menú es **¡JUGAR YA!** (sin conexión, con el caso que corresponde al avance del estudio); «Elegir caso» abre la preparación de siempre.
- **Diálogos saltables:** todos los diálogos tienen el botón «Saltar ▸▸», que salta el resto de la escena.
- **Mejoras al ganar cada combate:** el equipo elige 1 de 3 mejoras (Doctrina actualizada, Terno a medida, Termo de café, Zapatos cómodos, Sello de urgencia, Agenda de plazos, Código comentado) y tres raras (Asistente practicante, Jurisprudencia vinculante, Argumento de cierre). Valen para todo el equipo durante el expediente, así que ninguna partida se arma igual. Si nadie elige, el juego elige como lo haría un bot.
- **Desbloqueos del estudio entre partidas**, por expedientes cerrados como Fundado: Maletín del estudio (1: una mejora antes del primer combate), Biblioteca del estudio (2: mejoras raras), Segunda opinión (3: volver a sortear una vez por expediente) y Oficina propia (5: +4 de paciencia máxima). El menú y la sentencia muestran el próximo desbloqueo y cuántos expedientes faltan.
- **Más tensión:** desde el primer combate ganado aparece un enemigo más por sala, y otro desde el tercero. El jefe gana paciencia por cada mejora del equipo y por la fama del estudio, y los enemigos también se vuelven más duros con la fama, para que los desbloqueos no conviertan el juego en un paseo.
- Al terminar, la sentencia muestra el armado del equipo y el botón **¡OTRA PARTIDA!**.
- Servidor 0.12.0: acciones `mejora` (índice o nombre) y `resortear`; `avanzar` exige elegir antes la mejora. El estado trae `mejoras_ofrecidas`, `mejoras_tomadas`, `puede_volver_a_sortear`, el próximo desbloqueo, y el alcance y movimiento de cada combatiente.
- Balance con bots (1,000 partidas por caso, equipo de 2): caso 1 81 %, caso 2 63 %, caso 3 52 % (antes 85 %, 65 % y 59 %). Equipo de 4: 98 %, 83 % y 88 %. Con un estudio veterano (5 desbloqueos): 92 %, 61 % y 70 %.
- 126 pruebas (117 de lógica, 9 del servidor), 8 nuevas sobre mejoras y desbloqueos.

## v0.10.3 (12/11/2026)
- Portada ilustrada en alta resolución, con los cinco abogados del estudio frente al dragón de expedientes. A Gonzabio se le dibujaron los lentes, que no salieron en la imagen de Canva.
- Retratos de Gonzabio (con lentes) y Lion en alta resolución.
- `arte/integrar_ia.py` prepara el arte descargado de Canva.

## v0.10.2 (11/11/2026)
- Nuevo personaje de la trama: **Lion**, abogado investigador del estudio (terno gris, corbata roja, lentes, cabello negro). Lee la letra pequeña y los anexos. Aparece en el prólogo y en cada caso, y descubre el sello del Archivo Central que une los tres casos.
- Retrato provisional de Lion, generado con IA.

## v0.10.1 (11/11/2026)
- Nuevo personaje de la trama: **Gonzabio**, socio fundador del estudio. Arma los expedientes y los defiende como un escudo. Aparece en el prólogo y en la llegada, el jefe y la victoria de los casos, y es quien sigue la pista de los escritos perdidos hasta el Archivo Central.
- Retrato provisional de Gonzabio, generado con IA (`arte/LEEME.md`).

## v0.10.0 (11/11/2026)
Gráficos y tipografía con acabado de ilustración.

- **Tipografía:** los textos usan Alegreya y los títulos Cinzel, ambas con licencia libre OFL (ver `Resources/fuentes/LICENCIAS.txt`). Se usan sus variantes reales de negrita y cursiva. Los títulos grandes llevan contorno.
- **Logotipo propio:** letras doradas con relieve en Cinzel Decorative, filete y un sello de lacre con la balanza.
- **Portada nueva** (1024 × 1420, la proporción del celular): un dragón hecho de expedientes se enrosca en la Torre de Expedientes y lanza un torbellino de papeles. El equipo lo enfrenta de espaldas, con la pluma de la Civilista encendida. Detrás se ven el volcán, la luna y los arcos de sillar.
- **Estilo de dibujo animado clásico en todo el arte:** colores más saturados, sombras de corte nítido en tres tonos, brillo en los bordes y medallones con aro metálico y resplandor del bando. Los rótulos de las escenas usan la tipografía del juego.

## v0.9.0 (10/11/2026)
Optimización del código y mejora de gráficos con técnicas recursivas.

**Tablero y motor**
- Caminos reales: un rival bloquea el paso y un aliado deja pasar (pero no se puede terminar en su casilla). Rodear un obstáculo cuesta los pasos reales. Se calcula con un relleno recursivo con poda, sobre un mapa de 48 casillas que se reutiliza.
- El motor ya no repite búsquedas: un mapa de ocupación reemplaza las consultas sobre todos los combatientes, las fichas se ubican por id en un diccionario y el bot elige su casilla en una sola pasada.
- Medido con 9,000 partidas simuladas: de unas 2,300 a unas 4,800 partidas por segundo (2.1 veces más rápido) y de 368 KB a 135 KB de memoria por partida (63 % menos). El balance de los tres casos no cambió.

**Gráficos**
- Portada con cordillera y volcanes de crestas fractales (desplazamiento del punto medio) y un molle dibujado como árbol fractal.
- Muros de sillar con bloques de tamaños variados, partidos por subdivisión recursiva.
- Efectos nuevos: confeti al sacar ¡Fundado! y al ganar el caso, papelitos cuando cae un enemigo y chispas cuando explota el Plazo que Vence. Las piezas y los textos flotantes se reciclan, sin crear ni destruir objetos en cada golpe.

**Pruebas**
- 108 de lógica (5 nuevas de caminos) y 9 del servidor.

## v0.8.0 (10/11/2026)
Revisión general de gráficos, trama y jugabilidad.

**Jugabilidad**
- Cada enemigo tiene la mecánica del GDD: el Plazo que Vence explota en su tercer turno (inmovilizado, su plazo se suspende); la Notificación Defectuosa ataca a quien no corresponde; el Formalismo recibe la mitad del daño sin el «requisito correcto» (ventaja).
- Atacar a un enemigo inmovilizado es con ventaja (SRD), así Medida cautelar y Queja preparan el golpe.
- Nueva habilidad de la Civilista: Nulidad (reacción que anula la última acción enemiga y devuelve la paciencia quitada).
- Caso 3 «La buena pro imposible» en la Sala de Contrataciones, con Vuelva Mañana, Fraccionador y el jefe El Requisito Imposible, que cambia lo que exige cada 2 rondas.
- Con Reputación alta aparecen aliados: la Especialista Mendoza revela el requisito del jefe y el Suboficial Quispe pelea contra la red del Coimero.
- Dificultad ajustada con 1,000 partidas simuladas por caso y tamaño de equipo; los jefes escalan con el equipo.
- El turno termina solo cuando ya no queda acción ni movimiento; los botones muestran la recarga de las habilidades.

**Trama**
- Prólogo del Acto 1 y guion de cada caso: llegada, jefe, epílogo de victoria o derrota y descripciones de sala que varían entre partidas.
- Los colegas bot tienen nombre (Dra. Arce y Dr. Benítez).

**Gráficos y audio**
- 30 dibujos originales: fichas de personajes y monstruos, retratos de la trama, escenas de cada sala, portada, dado d20 y sello.
- Animaciones de movimiento, ataque, daño, caída, explosión del plazo y textos flotantes; cuadro de diálogo con retrato.
- Nueva portada y pantalla de preparación del expediente; botones redondeados.
- Efectos de sonido y tema de menú sintetizados por código (sin archivos de terceros), con botón para silenciar.
- 103 pruebas automáticas en la lógica y 9 en el servidor.

## v0.6.0 (10/11/2026)
- Motor de partida compartido (Expedientia.Logica.Sesion): el servidor y el celular juegan con las mismas reglas y el mismo protocolo de acciones.
- Cliente Unity 6: menú del estudio, tablero 6 × 8 vertical, dado animado con «Fundado» e «Improcedente», prueba jurídica de 20 segundos con corrección y enlace oficial, salas de trámite, audiencia, librería, cafetería y Coimero, y sentencia.
- Modo sin conexión (motor en el celular, progreso guardado) y modo en línea (servidor de partidas).
- Script de compilación del APK de Android para Unity en modo batch.
- 97 pruebas.

## v0.5.0 (10/11/2026)
- Script 28-vm-juego.sh: crea la VM 113 en Proxmox con Debian 13 y Docker y despliega el servidor; modos --desplegar, --estado y --revertir, con respaldo previo.

## v0.4.0 (10/11/2026)
- Servidor de partidas ASP.NET Core 8: API, WebSocket para jugar en equipo, turnos de 30 segundos con bot de reemplazo.
- Prueba jurídica servida por el servidor (la respuesta correcta no viaja al celular) con base legal y enlace al responder.
- Almacén en PostgreSQL (jugadores, estudios, resultados y preguntas) o en memoria.
- Panel de contenido en /panel: no deja marcar como verificada una pregunta sin revisor, fecha, base legal y enlace oficial.
- Dockerfile y docker-compose con PostgreSQL 17.
- Las 3 preguntas de ejemplo del GDD, en borrador.
- 93 pruebas (84 de lógica y 9 del servidor, también contra PostgreSQL).

## v0.3.0 (10/11/2026)
- Partida completa (expediente): 8 a 12 salas con combate, trámite, audiencia, librería, cafetería, Coimero y jefe.
- Jefe La Cola Infinita, que suma usuarios a la fila cada turno.
- Casos 1 y 2 del GDD; reloj del caso «Plazo en llamas» e «Improcedente por extemporáneo».
- Reputación, Expediente Disciplinario oculto, honorarios, experiencia y niveles del SRD.
- Bots más listos (habilidades y apelación); las habilidades de inmovilizar se recargan en 3 rondas.
- Silencio administrativo cuenta solo el silencio voluntario (estar inmovilizado no cuenta).
- 84 pruebas; con bots, el equipo gana cerca del 87 % de los expedientes (se ajustará con los colegas).

## v0.2.0 (10/11/2026)
- Combate por turnos en cuadrícula de 6 × 8 con acción, movimiento y reacción.
- Habilidades de Civilista y Administrativista, pasiva Silencio administrativo y Casación.
- Bot para enemigos y aliados; partidas reproducibles con semilla.
- 67 pruebas automáticas.

## v0.1.0 (10/11/2026)
- Estructura del repositorio, CI y plantilla de preguntas.
- Dados, atributos, competencia, iniciativa y prueba jurídica.
- 51 pruebas automáticas.
