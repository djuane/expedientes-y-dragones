#nullable enable
using System;
using System.Linq;
using System.Threading.Tasks;
using Expedientia.Logica.Expedientes;
using Expedientia.Logica.Persecucion;
using UnityEngine;
using UnityEngine.UI;

namespace Expedientia.Cliente
{
    /// <summary>
    /// Modo principal desde v0.15: perseguir a un integrante de la Cofradía del Folio Perdido de ciudad en ciudad,
    /// juntar sus rasgos para la orden de captura y alcanzarlo antes de que venza el plazo.
    /// Los casos los arma el Generador de la lógica (con pruebas automáticas); aquí solo se dibujan.
    /// </summary>
    public sealed partial class Controlador
    {
        private PartidaDePersecucion? _per;
        private string? _ultimaPreguntada;

        private const string ClaveCapturas = "pers-capturas";
        private const string ClaveHonorariosPersecucion = "pers-honorarios";
        private static string ClaveSemilla(int rango) => "pers-semilla-" + rango;

        private static int Capturas => PlayerPrefs.GetInt(ClaveCapturas, 0);
        private static Rango RangoActual => Catalogo.RangoPorCapturas(Capturas);

        // ───────────────────────────── Inicio ─────────────────────────────

        private async Task EmpezarPersecucion()
        {
            if (_ocupado) return;
            _ocupado = true;
            try
            {
                _estado = null; _fuente = null;
                var rango = RangoActual.Nivel;
                // Cada partida usa la semilla siguiente del rango: nunca se repite un caso seguido.
                var semilla = PlayerPrefs.GetInt(ClaveSemilla(rango), 1);
                PlayerPrefs.SetInt(ClaveSemilla(rango), semilla + 1);
                PlayerPrefs.Save();
                _per = new PartidaDePersecucion(Generador.Generar(rango, semilla));
                _ultimaPreguntada = null;
                Sonido.Musica(false);
                PintarPersecucion();
                await Decir(_per.Caso.Introduccion);
                PintarPersecucion();
            }
            finally { _ocupado = false; }
        }

        // ───────────────────────────── Ciudad ─────────────────────────────

        private void PintarPersecucion()
        {
            var p = _per!;
            if (p.Termino) { MostrarFinDePersecucion(); return; }
            Ui.Limpiar(_raiz);
            var caso = p.Caso;
            var ciudad = Catalogo.Ciudad(p.Ciudad);
            var quedan = p.HorasRestantes;

            // Cabecera: qué se robaron, cuándo vence y el reloj.
            var cab = Ui.Panel(_raiz, "Cabecera", new Color(0.06f, 0.05f, 0.1f, 0.9f)).Anclar(0, 0.925f, 1, 1);
            Ui.Texto(Ui.Vacio(cab, "T").Anclar(0.03f, 0.45f, 0.66f, 1), Mayuscula(caso.Botin), 32, Ui.Dorado, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Texto(Ui.Vacio(cab, "S").Anclar(0.03f, 0, 0.66f, 0.5f), $"Vence el {CasoDePersecucion.Reloj(caso.HoraLimite)}", 26, Ui.Pergamino, TextAnchor.MiddleLeft, FontStyle.Italic);
            Ui.Texto(Ui.Vacio(cab, "H").Anclar(0.66f, 0.05f, 0.97f, 0.95f), $"{CasoDePersecucion.Reloj(p.Hora)}\nquedan {quedan} h", 32,
                quedan <= 12 ? Ui.Carmesi : Ui.Dorado, TextAnchor.MiddleRight, FontStyle.Bold);

            // Postal de la ciudad con su ubicación en el mapa de puntos.
            var postal = Ui.Vacio(_raiz, "Postal").Anclar(0, 0.70f, 1, 0.925f);
            Ui.Imagen(postal, "Fondo", Arte.Sprite("fondo-mesa"), false).color = new Color(1, 1, 1, 0.35f);
            Ui.Panel(postal, "Velo", new Color(0.12f, 0.09f, 0.2f, 0.75f)).Anclar(0, 0, 1, 1);
            MapaDePuntos(Ui.Vacio(postal, "Mapa").Anclar(0.74f, 0.04f, 0.98f, 0.96f), new string[0], false);
            Ui.Texto(Ui.Vacio(postal, "R").Anclar(0.04f, 0.74f, 0.72f, 0.92f), "REGIÓN " + ciudad.Region.ToUpperInvariant(), 24, Ui.Pergamino, TextAnchor.MiddleLeft);
            Ui.Texto(Ui.Vacio(postal, "N").Anclar(0.04f, 0.46f, 0.72f, 0.76f), ciudad.Nombre.ToUpperInvariant(), 64, Ui.Dorado, TextAnchor.MiddleLeft, FontStyle.Bold).ConSombra(3);
            Ui.Texto(Ui.Vacio(postal, "D").Anclar(0.04f, 0.04f, 0.72f, 0.46f), ciudad.Postal, 26, Ui.Pergamino, TextAnchor.UpperLeft, FontStyle.Italic);

            // Estado: ¿vamos bien?
            var orden = p.Orden == null ? null : Catalogo.Sospechoso(p.Orden);
            string? estado = null; var bien = true;
            if (!p.EnRuta && _ultimaPreguntada == p.Ciudad) { estado = $"Aquí nadie lo vio. Vuelve a {Catalogo.Ciudad(caso.Ruta[p.CiudadesDeRutaAlcanzadas - 1]).Nombre} y relee las pistas."; bien = false; }
            else if (p.Ciudad == caso.Destino) { estado = orden != null ? $"Está muy cerca. Llevas la orden contra {orden.Nombre}." : "Está muy cerca… ¡y todavía no tienes orden de captura!"; bien = orden != null; }
            else if (p.EnRuta && p.CiudadesDeRutaAlcanzadas > 1) estado = $"Vas tras la pista: ciudad {p.CiudadesDeRutaAlcanzadas} de la ruta.";
            if (estado != null)
                Ui.Texto(Ui.PanelRedondeado(_raiz, "Estado", bien ? new Color(0.18f, 0.42f, 0.18f, 0.6f) : new Color(0.78f, 0.27f, 0.18f, 0.5f)).Anclar(0.03f, 0.64f, 0.97f, 0.695f),
                    estado, 28, Ui.Pergamino);

            // Los tres sitios donde preguntar.
            var zona = Ui.Vacio(_raiz, "Sitios").Anclar(0.04f, 0.40f, 0.96f, 0.63f);
            var decl = p.ParadaActual.Declaraciones;
            for (var i = 0; i < decl.Count; i++)
            {
                var d = decl[i];
                var s = Catalogo.Sitio(d.Sitio);
                var hecho = p.Preguntado(d.Sitio);
                var id = d.Sitio;
                Ui.Boton(Ui.Vacio(zona, "S" + i).Anclar(0, 1f - (i + 1) / 3f, 1, 1f - i / 3f, 5),
                    $"{(hecho ? "✓ " : "")}{s.Nombre}  ({PartidaDePersecucion.HorasPorPregunta} h)\n<i>{d.Testigo}</i>",
                    () => _ = Preguntar(id), hecho ? Ui.Tinta : Ui.Aliado, Ui.Pergamino, 30).GetComponentInChildren<Text>().supportRichText = true;
            }

            // Lo que ya dijeron en esta ciudad.
            var dichos = p.Libreta.Where(n => n.Ciudad == p.Ciudad).Select(n => "«" + n.Texto + "»").ToList();
            if (dichos.Count > 0)
                Ui.Texto(Ui.Vacio(_raiz, "Dichos").Anclar(0.05f, 0.15f, 0.95f, 0.39f), string.Join("\n", dichos), 26, Ui.Pergamino, TextAnchor.UpperLeft, FontStyle.Italic);
            else
                Ui.Texto(Ui.Vacio(_raiz, "Tip").Anclar(0.05f, 0.2f, 0.95f, 0.36f),
                    "Pregunta en los sitios: los testigos describen la siguiente ciudad sin nombrarla y, a veces, cómo es el prófugo.", 28, Ui.Dorado, TextAnchor.MiddleCenter, FontStyle.Italic);

            // Barra inferior.
            var barra = Ui.Vacio(_raiz, "Barra").Anclar(0.02f, 0.015f, 0.98f, 0.14f);
            var final = p.Ciudad == caso.Destino;
            Ui.Boton(Ui.Vacio(barra, "Viajar").Anclar(0, 0, 0.24f, 1, 5), "Viajar", () => { if (!final) MostrarViajes(); }, final ? Ui.Tinta : Ui.Carmesi, Ui.Pergamino, 32);
            Ui.Boton(Ui.Vacio(barra, "Registro").Anclar(0.25f, 0, 0.49f, 1, 5), orden != null ? "Orden ✓" : "Registro", () => MostrarRegistro(),
                orden != null ? Ui.Hex("#2F6B2F") : Ui.Aliado, Ui.Pergamino, 32);
            Ui.Boton(Ui.Vacio(barra, "Libreta").Anclar(0.5f, 0, 0.74f, 1, 5), "Libreta", () => MostrarLibreta(), Ui.Tinta, Ui.Pergamino, 32);
            Ui.Boton(Ui.Vacio(barra, "Lion").Anclar(0.75f, 0, 1, 1, 5), $"Lion ({p.ConsejosRestantes})", () => _ = ConsejoDeLion(), Ui.Tinta, Ui.Pergamino, 32);
        }

        private static string Mayuscula(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);

        /// <summary>Puntos de las ciudades según sus coordenadas (sin silueta del país); resalta destinos y la ciudad actual.</summary>
        private void MapaDePuntos(RectTransform zona, string[] resaltar, bool nombres)
        {
            const double lon0 = -81.8, lon1 = -68.2, lat0 = -0.8, lat1 = -18.9;
            foreach (var c in Catalogo.Ciudades)
            {
                var x = (float)((c.Longitud - lon0) / (lon1 - lon0));
                var y = 1f - (float)((c.Latitud - lat0) / (lat1 - lat0));
                var aqui = _per != null && c.Id == _per.Ciudad;
                var res = resaltar.Contains(c.Id);
                var r = aqui ? 0.035f : res ? 0.028f : 0.014f;
                var punto = Ui.PanelRedondeado(zona, c.Id, aqui ? Ui.Carmesi : res ? Ui.Aliado : new Color(0.89f, 0.69f, 0.29f, 0.45f));
                punto.Anclar(x - r, y - r * 0.75f, x + r, y + r * 0.75f);
                if (nombres || res || aqui)
                    Ui.Texto(Ui.Vacio(zona, c.Id + "N").Anclar(x + r, y - 0.03f, Math.Min(1.3f, x + 0.45f), y + 0.03f), c.Nombre, res || aqui ? 26 : 20,
                        res || aqui ? Ui.Pergamino : new Color(1, 1, 1, 0.6f), TextAnchor.MiddleLeft, res || aqui ? FontStyle.Bold : FontStyle.Normal);
            }
        }

        // ───────────────────────────── Acciones ─────────────────────────────

        private async Task Preguntar(string sitio)
        {
            if (_ocupado || _per == null) return;
            _ocupado = true;
            try
            {
                _ultimaPreguntada = _per.Ciudad;
                var r = _per.Preguntar(sitio);
                Sonido.Tocar("paso", 0.9f, 0.5f);
                if (r.Durmio) await Sello("Se hizo de noche…", Ui.Dorado, "paso");
                await Decir(r.Lineas);
                if (r.Encuentro) await Sello(_per.Fin == FinDePersecucion.Capturado ? "¡CAPTURADO!" : "¡SE ESCAPÓ!",
                    _per.Fin == FinDePersecucion.Capturado ? Ui.Hex("#7BD67B") : Ui.Carmesi, _per.Fin == FinDePersecucion.Capturado ? "fundado" : "improcedente");
                else if (_per.Fin == FinDePersecucion.SinPlazo) await Sello("PLAZO VENCIDO", Ui.Carmesi, "improcedente");
                PintarPersecucion();
            }
            catch (InvalidOperationException ex) { Anotar(ex.Message); }
            finally { _ocupado = false; }
        }

        private void MostrarViajes()
        {
            var p = _per!;
            var destinos = p.Destinos.ToArray();
            var fondo = Ui.Panel(_raiz, "Viajes", new Color(0, 0, 0, 0.9f)).Anclar(0, 0, 1, 1);
            Ui.Texto(Ui.Vacio(fondo, "T").Anclar(0.04f, 0.91f, 0.96f, 0.98f), "¿A DÓNDE VIAJAMOS?", 52, Ui.Dorado, TextAnchor.MiddleCenter, FontStyle.Bold);
            var mapa = Ui.PanelRedondeado(fondo, "Mapa", new Color(0.89f, 0.84f, 0.71f, 0.12f)).Anclar(0.1f, 0.47f, 0.9f, 0.9f);
            MapaDePuntos(Ui.Vacio(mapa, "Puntos").Anclar(0.05f, 0.03f, 0.75f, 0.97f), destinos, false);
            for (var i = 0; i < destinos.Length; i++)
            {
                var d = destinos[i];
                var arriba = 0.45f - i * 0.075f;
                Ui.Boton(Ui.Vacio(fondo, "D" + i).Anclar(0.06f, arriba - 0.068f, 0.94f, arriba, 4),
                    $"{Catalogo.Ciudad(d).Nombre}  ·  {Catalogo.HorasDeViaje(p.Ciudad, d)} h de viaje", () => { Destroy(fondo.gameObject); _ = Viajar(d); }, Ui.Pergamino, Ui.Noche, 36);
            }
            Ui.Texto(Ui.Vacio(fondo, "N").Anclar(0.06f, 0.1f, 0.94f, 0.15f),
                p.EnRuta ? "Relee lo que dijeron los testigos antes de elegir." : "Aquí nadie lo vio: solo puedes volver.", 28, Ui.Pergamino, TextAnchor.MiddleCenter, FontStyle.Italic);
            Ui.Boton(Ui.Vacio(fondo, "X").Anclar(0.3f, 0.03f, 0.7f, 0.09f, 4), "Cerrar", () => Destroy(fondo.gameObject), Ui.Tinta, Ui.Pergamino, 34);
        }

        private async Task Viajar(string ciudad)
        {
            if (_ocupado || _per == null) return;
            _ocupado = true;
            try
            {
                var r = _per.Viajar(ciudad);
                if (_per.Fin == FinDePersecucion.SinPlazo) { await Decir(r.Lineas); await Sello("PLAZO VENCIDO", Ui.Carmesi, "improcedente"); }
                else
                {
                    await Sello("✈ " + Catalogo.Ciudad(ciudad).Nombre, Ui.Pergamino, "paso");
                    if (r.Durmio) await Sello("Se hizo de noche…", Ui.Dorado, "paso");
                }
                PintarPersecucion();
            }
            catch (InvalidOperationException ex) { Anotar(ex.Message); }
            finally { _ocupado = false; }
        }

        private async Task ConsejoDeLion()
        {
            if (_ocupado || _per == null) return;
            _ocupado = true;
            try { await Decir(_per.PedirConsejo().Lineas); PintarPersecucion(); }
            finally { _ocupado = false; }
        }

        // ───────────────────────────── Registro y orden ─────────────────────────────

        private void MostrarRegistro()
        {
            var p = _per!;
            var fondo = Ui.Panel(_raiz, "Registro", new Color(0, 0, 0, 0.92f)).Anclar(0, 0, 1, 1);
            Ui.Texto(Ui.Vacio(fondo, "T").Anclar(0.04f, 0.92f, 0.96f, 0.98f), "REGISTRO DE LA COFRADÍA", 50, Ui.Dorado, TextAnchor.MiddleCenter, FontStyle.Bold);
            Ui.Texto(Ui.Vacio(fondo, "N").Anclar(0.05f, 0.875f, 0.95f, 0.92f), "Toca cada rasgo para marcar lo que dijeron los testigos.", 28, Ui.Pergamino, TextAnchor.MiddleCenter, FontStyle.Italic);
            var tipos = Enum.GetValues(typeof(TipoRasgo)).Cast<TipoRasgo>().ToArray();
            for (var i = 0; i < tipos.Length; i++)
            {
                var t = tipos[i];
                var arriba = 0.865f - i * 0.06f;
                Ui.Texto(Ui.Vacio(fondo, "L" + i).Anclar(0.05f, arriba - 0.055f, 0.4f, arriba), Catalogo.NombreDeRasgo(t), 32, Ui.Pergamino, TextAnchor.MiddleLeft);
                var valor = p.Marcados.TryGetValue(t, out var v) ? v : "No sé";
                Ui.Boton(Ui.Vacio(fondo, "V" + i).Anclar(0.42f, arriba - 0.055f, 0.95f, arriba, 3), valor + "  ▸", () =>
                {
                    // Recorre: No sé → cada valor → No sé.
                    var valores = Catalogo.Valores(t).ToList();
                    var actual = p.Marcados.TryGetValue(t, out var a) ? valores.IndexOf(a) : -1;
                    p.Marcar(t, actual + 1 < valores.Count ? valores[actual + 1] : null);
                    Destroy(fondo.gameObject);
                    MostrarRegistro();
                }, p.Marcados.ContainsKey(t) ? Ui.Pergamino : Ui.Tinta, p.Marcados.ContainsKey(t) ? Ui.Noche : Ui.Pergamino, 32);
            }

            // Los doce sospechosos; los que no coinciden se apagan.
            var candidatos = p.Candidatos.Select(s => s.Id).ToHashSet();
            var todos = Catalogo.Sospechosos;
            for (var i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                int f = i / 3, c = i % 3;
                var celda = Ui.PanelRedondeado(fondo, s.Id, candidatos.Contains(s.Id) ? Ui.Pergamino : new Color(1, 1, 1, 0.08f))
                    .Anclar(0.04f + c * 0.31f, 0.5f - (f + 1) * 0.085f, 0.04f + (c + 1) * 0.31f, 0.5f - f * 0.085f, 4);
                Ui.Imagen(Ui.Vacio(celda, "R").Anclar(0.03f, 0.1f, 0.33f, 0.9f), "R", Arte.Sprite(s.Retrato)).color = candidatos.Contains(s.Id) ? Color.white : new Color(1, 1, 1, 0.3f);
                Ui.Texto(Ui.Vacio(celda, "N").Anclar(0.36f, 0.05f, 0.98f, 0.95f), $"{s.Nombre}\n«{s.Apodo}»", 22,
                    candidatos.Contains(s.Id) ? Ui.Noche : new Color(1, 1, 1, 0.35f), TextAnchor.MiddleLeft);
            }

            var texto = candidatos.Count == 1 ? $"Pedir orden contra {Catalogo.Sospechoso(candidatos.First()).Nombre} (1 h)" : $"Quedan {candidatos.Count}: falta un rasgo";
            Ui.Boton(Ui.Vacio(fondo, "Orden").Anclar(0.05f, 0.1f, 0.95f, 0.165f, 3), texto, () => { Destroy(fondo.gameObject); _ = PedirOrden(); },
                candidatos.Count == 1 ? Ui.Carmesi : Ui.Tinta, Ui.Pergamino, 34);
            if (p.Orden != null)
                Ui.Texto(Ui.Vacio(fondo, "Vig").Anclar(0.05f, 0.165f, 0.95f, 0.15f + 0.05f), $"Orden vigente contra {Catalogo.Sospechoso(p.Orden).Nombre}.", 26, Ui.Dorado, TextAnchor.MiddleCenter, FontStyle.Italic);
            Ui.Boton(Ui.Vacio(fondo, "X").Anclar(0.3f, 0.025f, 0.7f, 0.085f, 4), "Cerrar", () => { Destroy(fondo.gameObject); PintarPersecucion(); }, Ui.Tinta, Ui.Pergamino, 34);
        }

        private async Task PedirOrden()
        {
            if (_ocupado || _per == null) return;
            _ocupado = true;
            try
            {
                var antes = _per.Orden;
                var r = _per.PedirOrden();
                if (r.Durmio) await Sello("Se hizo de noche…", Ui.Dorado, "paso");
                await Decir(r.Lineas);
                if (_per.Orden != null && _per.Orden != antes) await Sello("ORDEN FIRMADA", Ui.Hex("#7BD67B"), "fundado");
                if (_per.Fin == FinDePersecucion.SinPlazo) await Sello("PLAZO VENCIDO", Ui.Carmesi, "improcedente");
                PintarPersecucion();
            }
            finally { _ocupado = false; }
        }

        private void MostrarLibreta()
        {
            var p = _per!;
            var fondo = Ui.Panel(_raiz, "Libreta", new Color(0, 0, 0, 0.92f)).Anclar(0, 0, 1, 1);
            Ui.Texto(Ui.Vacio(fondo, "T").Anclar(0.04f, 0.92f, 0.96f, 0.98f), "LIBRETA", 56, Ui.Dorado, TextAnchor.MiddleCenter, FontStyle.Bold);
            // Las notas más recientes primero: lo último que se oyó es lo que decide el próximo viaje.
            var notas = p.Libreta.Reverse().Take(10)
                .Select(n => $"<b>{Catalogo.Ciudad(n.Ciudad).Nombre} · {Catalogo.Sitio(n.Sitio).Nombre}:</b> {n.Texto}").ToList();
            var t = Ui.Texto(Ui.Vacio(fondo, "Notas").Anclar(0.05f, 0.12f, 0.95f, 0.9f),
                notas.Count == 0 ? "Todavía no preguntaste nada." : string.Join("\n\n", notas), 26, Ui.Pergamino, TextAnchor.UpperLeft);
            t.supportRichText = true;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 18; t.resizeTextMaxSize = 26;
            Ui.Boton(Ui.Vacio(fondo, "X").Anclar(0.3f, 0.03f, 0.7f, 0.09f, 4), "Cerrar", () => Destroy(fondo.gameObject), Ui.Tinta, Ui.Pergamino, 34);
        }

        // ───────────────────────────── Final ─────────────────────────────

        private void MostrarFinDePersecucion()
        {
            var p = _per!;
            var caso = p.Caso;
            var gano = p.Fin == FinDePersecucion.Capturado;
            var antes = RangoActual;
            if (gano && PlayerPrefs.GetString("pers-ultimo", "") != caso.Id)
            {
                PlayerPrefs.SetString("pers-ultimo", caso.Id);
                PlayerPrefs.SetInt(ClaveCapturas, Capturas + 1);
                PlayerPrefs.SetInt(ClaveHonorariosPersecucion, PlayerPrefs.GetInt(ClaveHonorariosPersecucion, 0) + p.Honorarios);
                PlayerPrefs.Save();
            }
            var ahora = RangoActual;
            var prof = Catalogo.Sospechoso(caso.Profugo);
            var motivo = gano ? "" : p.Fin == FinDePersecucion.SinPlazo ? "Se venció el plazo." : p.Orden != null ? "La orden era contra otra persona." : "Llegaste sin orden de captura.";

            Ui.Limpiar(_raiz);
            Ui.Imagen(Ui.Vacio(_raiz, "Fondo").Anclar(0, 0, 1, 1), "Arte", Arte.Sprite("fondo-mesa"), false).color = new Color(1, 1, 1, 0.25f);
            var carta = Ui.PanelRedondeado(_raiz, "Carta", Ui.Pergamino).Anclar(0.06f, 0.2f, 0.94f, 0.85f);
            Ui.Texto(Ui.Vacio(carta, "T").Anclar(0.05f, 0.84f, 0.95f, 0.96f), gano ? "CASO CERRADO" : "SE ESCAPÓ", 58, Ui.Noche, TextAnchor.MiddleCenter, FontStyle.Bold);
            Ui.Texto(Ui.Vacio(carta, "S").Anclar(0.05f, 0.68f, 0.95f, 0.84f), gano ? "CAPTURADO" : "PRÓFUGO", 76, gano ? Ui.Hex("#2F6B2F") : Ui.Carmesi, TextAnchor.MiddleCenter, FontStyle.Bold);
            Ui.Imagen(Ui.Vacio(carta, "R").Anclar(0.36f, 0.47f, 0.64f, 0.67f), "R", Arte.Sprite(prof.Retrato));
            var ruta = string.Join(" → ", caso.Ruta.Select(c => Catalogo.Ciudad(c).Nombre));
            var texto = $"{prof.Nombre}, «{prof.Apodo}». {motivo}\nRuta: {ruta}\nViajes equivocados: {p.ViajesEquivocados} · horas que sobraron: {p.HorasRestantes}"
                + (gano ? $"\nHonorarios: S/ {p.Honorarios} (de ficción)" : "")
                + (ahora.Nivel > antes.Nivel ? $"\n¡Ascenso! Ahora eres {ahora.Nombre}." : "");
            Ui.Texto(Ui.Vacio(carta, "D").Anclar(0.06f, 0.04f, 0.94f, 0.46f), texto, 30, Ui.Noche, TextAnchor.UpperCenter);
            Ui.Boton(Ui.Vacio(_raiz, "Otra").Anclar(0.06f, 0.08f, 0.94f, 0.17f, 4), "¡OTRA PERSECUCIÓN!", () => _ = EmpezarPersecucion(), Ui.Carmesi, Ui.Pergamino, 48);
            Ui.Boton(Ui.Vacio(_raiz, "Volver").Anclar(0.3f, 0.015f, 0.7f, 0.07f, 4), "Al estudio", () => MostrarMenu(), Ui.Tinta, Ui.Pergamino, 34);
        }
    }
}
