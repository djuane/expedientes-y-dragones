using Expedientia.Logica.Expedientes;

namespace Expedientia.Logica.Investigacion
{
    public static partial class CasosDeInvestigacion
    {
        public const string Cardenas = "Sr. Cárdenas, el notificador";
        public const string Vecina = "Doña Pocha";
        public const string Registradora = "La registradora";

        /// <summary>
        /// Caso 2: una cédula dejada en la casa equivocada. Se gana probando dónde y cuándo llegó de verdad la notificación,
        /// y en la teoría del caso hay que contar los días hábiles con el feriado judicial.
        /// </summary>
        public static readonly CasoDeInvestigacion PlazoEnLlamas = new CasoDeInvestigacion(
            "plazo-en-llamas", 2, "El plazo en llamas",
            "La cédula dice que la recibió la esposa del cliente. El cliente no tiene esposa.",
            horas: 11,
            introduccion: Ls(
                L(N, "Expedientia, martes 18, 7:00 a. m. La audiencia es a las 6 de la tarde. El estudio madrugó: tiene once horas."),
                L(C, "Doctores, ayer apelé mi sentencia y hoy me la rechazan. Dicen que me notificaron el lunes 3 y que el plazo ya venció."),
                L(C, "La cédula dice que la recibió «mi esposa, la señora Pérez». Doctor, ¿usted me ve cara de casado?"),
                L(G, "Si la cédula se dejó mal, la notificación no vale y el plazo no empezó a correr el lunes 3. Hay que probarlo."),
                L(Li, "Y hay que contar bien los días. En el vademécum están las reglas del plazo. Los feriados judiciales, en cambio, hay que buscarlos."),
                L(G, "Cuando tengamos la historia completa, armen la teoría del caso. Si cuadra, entramos a la audiencia con una objeción preparada.")),
            pruebas: new[]
            {
                new Prueba("rechazo", "Resolución que rechaza la apelación", "Rechaza la apelación del lunes 17 por extemporánea: cuenta el plazo desde la cédula del lunes 3."),
                new Prueba("cedula", "Cédula de notificación", "«Jr. Los Sauces 241. Lunes 3, 10:00. Puerta verde, dos pisos. Recibió: Sra. Pérez (esposa).» Firma del notificador."),
                new Prueba("vecina", "La vecina del 214", "El cliente dice que el sobre se lo dio la vecina del 214, Doña Pocha.", presentable: false),
                new Prueba("fachada", "Foto de la fachada del 241", "La casa del cliente: puerta azul, un solo piso. La puerta verde de dos pisos es la del 214."),
                new Prueba("declaracion", "Declaración de Doña Pocha", "«El lunes 3 un joven dejó el sobre en mi casa, el 214. Viajé y se lo di al vecino el miércoles 12.» Firmada."),
                new Prueba("soltero", "Constancia de estado civil", "Registro Civil de Expedientia: el cliente es soltero. Nunca se casó."),
                new Prueba("hojaruta", "Hoja de ruta del lunes 3", "Ruta del Sr. Cárdenas: «Jr. Los Sauces 214 — entregado», con su visto. No figura el 241."),
                new Prueba("casillero", "El casillero de Cárdenas", "Don Eusebio dice que los notificadores guardan sus planillas de metas en el vestuario.", presentable: false),
                new Prueba("planilla", "Planilla de metas", "«Meta: 80 cédulas diarias. Cédula no entregada = descuento.» Visto bueno con sello del Archivo Central."),
                new Prueba("feriado", "Calendario judicial", "Viernes 14: Día del Expediente, feriado judicial. Los juzgados no atienden.", presentable: false),
                new Prueba("meta", "La meta de la Central", "La jefa de la Central de Notificaciones repite que «80 al día no es nada».", presentable: false),
                new Prueba("corregida", "Cédula «corregida»", "Una cédula con otra fecha y sin registro. La vendió el Coimero.", viciada: true),
            },
            pruebasIniciales: new[] { "rechazo", "cedula" },
            lugares: new[]
            {
                new Lugar("estudio", "El estudio", "Gonzabio subraya la cédula con tres colores distintos.", "fondo-mesa", new[]
                {
                    new Hallazgo("c2-estudio-gonzabio", "Repasar el caso con Gonzabio", Ls(
                        L(G, "La cédula dice 241, que es la casa del cliente. Pero dice «puerta verde, dos pisos» y «esposa»."),
                        L(G, "Dos detalles raros en una sola línea. Los notificadores apurados escriben de memoria.")), horas: 0),
                    new Hallazgo("c2-estudio-lion", "Leer la cédula con Lion", Ls(
                        L(Li, "La firma de quien recibió es un garabato. Y la hora, las 10:00, es la misma de otras veinte cédulas de ese día."),
                        L(Li, "Nadie entrega veinte cédulas a la misma hora. Esta se llenó en serie.")), horas: 1),
                }),
                new Lugar("casa", "Casa del cliente (Los Sauces 241)", "Una casa de un piso con la puerta azul. La mamá del cliente riega los geranios.", "escena-pasillo", new[]
                {
                    new Hallazgo("c2-casa-cliente", "Preguntar cómo le llegó el sobre", Ls(
                        L(C, "Vivo aquí con mi mamá. Esposa no tengo; novia tampoco, gracias por preguntar."),
                        L(C, "El sobre me lo dio la vecina del 214, Doña Pocha, cuando volvió de viaje."),
                        L(Li, "Entonces la cédula no se dejó aquí. Hay que hablar con esa vecina.")), da: "vecina", clave: true),
                    new Hallazgo("c2-casa-foto", "Fotografiar la fachada", Ls(
                        L(N, "Puerta azul, un solo piso, un número 241 de bronce bien visible."),
                        L(G, "La cédula dice «puerta verde, dos pisos». Esta casa no es esa casa.")), da: "fachada", clave: true),
                    new Hallazgo("c2-casa-mama", "Tomar un té con la mamá del cliente", Ls(
                        L(N, "La señora cuenta, con detalle, cómo su hijo se negó a casarse en 2011, en 2015 y en 2019."),
                        L(G, "Muy ilustrativo… y nada que podamos presentar. Se nos fue una hora.")), horas: 1),
                }),
                new Lugar("vecina", "Casa de Doña Pocha (Los Sauces 214)", "Dos pisos, puerta verde y un perro que ladra a los ternos.", "escena-pasillo", requiere: "vecina", hallazgos: new[]
                {
                    new Hallazgo("c2-vecina", "Hablar con Doña Pocha", Ls(
                        L(Vecina, "¿El sobre del juzgado? Lo dejó un joven el lunes 3. Le dije que no era para mí, pero se fue corriendo."),
                        L(Vecina, "Yo me fui a la sierra por el santo de mi comadre. Volví el miércoles 12 y ahí nomás se lo di al vecino."),
                        L(Vecina, "Si quieren, se lo firmo. Yo no miento ni en las encuestas."),
                        L(G, "Declaración firmada: el sobre llegó al 214 el lunes 3 y al cliente recién el miércoles 12.")), da: "declaracion", clave: true),
                }),
                new Lugar("registro", "Registro Civil", "Ventanilla única, sello único, paciencia infinita.", "escena-tramite", new[]
                {
                    new Hallazgo("c2-registro", "Pedir la constancia de estado civil", Ls(
                        L(Registradora, "Estado civil del señor: soltero. Sin matrimonios inscritos. ¿Algo más? ¿No? Siguiente."),
                        L(Li, "Una «esposa» que el Estado no conoce. El notificador inventó a quien recibió.")), da: "soltero", clave: true),
                }),
                new Lugar("central", "Central de Notificaciones", "Motos, sobres y una pizarra con nombres y números en rojo.", "fondo-mesa", new[]
                {
                    new Hallazgo("c2-central-jefa", "Hablar con la jefa de la Central", Ls(
                        L(N, "La jefa no levanta la vista de la pizarra: «Ochenta al día no es nada, doctor. El que no llega, no cobra»."),
                        L(Li, "Ochenta cédulas al día. Eso explica las prisas. Pero de palabra no nos sirve.")), da: "meta", horas: 1),
                    new Hallazgo("c2-central-hoja", "Pedir la hoja de ruta del lunes 3", Ls(
                        L(N, "Con la declaración de la vecina, la jefa no puede negarse. Saca la hoja de ruta del Sr. Cárdenas."),
                        L(Li, "«Jr. Los Sauces 214 — entregado». Con su visto. El 241 ni aparece."),
                        L(G, "Escribió una casa en la ruta y otra en la cédula. Ese papel va al expediente.")), da: "hojaruta", requiere: "declaracion", clave: true),
                }),
                new Lugar("biblioteca", "Biblioteca de la Corte", "Códigos subrayados por generaciones y un calendario judicial en la pared.", "escena-libreria", new[]
                {
                    new Hallazgo("c2-biblioteca-calendario", "Revisar el calendario judicial", Ls(
                        L(N, "Viernes 14, en rojo: «Día del Expediente. Feriado judicial»."),
                        L(Li, "Un feriado judicial no cuenta para el plazo. Eso le suma un día al cliente. Anótenlo para la teoría del caso.")), da: "feriado", horas: 1),
                }),
                new Lugar("pasillo", "Pasillo del juzgado", "Café, rumores y un señor muy amable que siempre está ahí.", "escena-cafeteria", new[]
                {
                    new Hallazgo("c2-pasillo-eusebio", "Tomar un café con Don Eusebio", Ls(
                        L(E, "¿Cárdenas? Buen muchacho, pero lo tienen con la lengua afuera. Ochenta cédulas al día, doctor."),
                        L(E, "Las planillas de metas las guardan en el vestuario de la Central, en los casilleros. Nadie les pone candado."),
                        L(Li, "Si esas planillas existen, explican por qué la cédula se llenó sin mirar la casa.")), da: "casillero", clave: true),
                    new Hallazgo("c2-pasillo-coimero", "Escuchar al señor amable del pasillo", Ls(
                        L(K, "Doctor, por una propina le consigo una cédula «corregida» con la fecha que usted quiera."),
                        L(N, "El estudio acepta el papel. Gonzabio lo guarda con dos dedos, como si quemara."),
                        L(G, "Esto no entra a mi expediente. Si lo presentamos, el que se quema es el estudio.")), da: "corregida", atajo: true),
                }),
                new Lugar("vestuario", "Vestuario de la Central", "Casilleros abollados, cascos de moto y olor a liniment.", "fondo-contrataciones", requiere: "casillero", hallazgos: new[]
                {
                    new Hallazgo("c2-vestuario", "Revisar el casillero de Cárdenas", Ls(
                        L(N, "Sin candado, como dijo Don Eusebio. Adentro: un casco, un pan con pollo y una planilla doblada en cuatro."),
                        L(Li, "«Meta: 80 cédulas diarias. Cédula no entregada = descuento.» Y el visto bueno tiene un sello…"),
                        L(G, "…del Archivo Central. Otra vez. Ese archivo está en todos lados menos donde debería.")), da: "planilla", clave: true),
                }),
            },
            pretensiones: new[]
            {
                new Pretension("Que se anule la sentencia porque el cliente no está de acuerdo con ella.", false, Ls(
                    L(Li, "Eso se discute en la apelación, no hoy. Hoy solo importa si la apelación llegó a tiempo."),
                    L(V, "Doctor, no adelante el fondo. Lo tendré presente."))),
                new Pretension("Que se declare que la cédula del lunes 3 no surtió efecto y se tenga por presentada a tiempo la apelación del lunes 17.", true, Ls(
                    L(G, "Exacto. Si la notificación no vale, el plazo corre desde que el cliente la recibió de verdad."))),
                new Pretension("Que se sancione al notificador y se le descuente el sueldo.", false, Ls(
                    L(G, "Eso no le devuelve la apelación al cliente. Y el notificador ya tiene bastantes descuentos."),
                    L(V, "Esta audiencia no es disciplinaria, doctor. Lo tendré presente."))),
            },
            antesDeLaAudiencia: Ls(
                L(N, "6:00 p. m. Sala de audiencias. La Doctora Valdivia hojea la cédula con el ceño fruncido."),
                L(V, "El estudio sostiene que la notificación del lunes 3 no vale. Llamo al notificador."),
                L(Li, "Repregunten si dudan. Y recuerden: una prueba por mentira, en la frase justa.")),
            testimonios: new[]
            {
                new Testimonio(Cardenas, "Sobre la entrega", Ls(L(Cardenas, "Yo entregué esa cédula como se debe, señora jueza. Quince años en la calle.")), new[]
                {
                    new LineaDeTestimonio("Llevo quince años notificando. Jamás me equivoco de puerta.", Ls(
                        L(Cardenas, "Jamás. Tengo memoria de elefante."),
                        L(Li, "Los elefantes no hacen ochenta entregas al día."))),
                    new LineaDeTestimonio("La cédula la recibió la esposa del señor, la señora Pérez.", Ls(
                        L(Cardenas, "Una señora muy amable. Me dijo «Pérez» y yo anoté «esposa». Lógico."),
                        L(G, "¿Lógico? Habría que ver qué dice el Registro Civil.")), "soltero", Ls(
                        L(G, "Constancia de estado civil: el cliente es soltero. Nunca se casó."),
                        L(C, "¡Se lo dije! Ni novia tengo."),
                        L(Cardenas, "Bueno… una señora. Pensé que era la esposa."),
                        L(V, "Usted no está para pensar, testigo. Está para anotar lo que ve."))),
                    new LineaDeTestimonio("Ella firmó y se quedó con el sobre.", Ls(
                        L(Cardenas, "Firmó clarito. Bueno, clarito para ser una firma."))),
                }),
                new Testimonio(Cardenas, "Sobre la casa", Ls(L(Cardenas, "Una señora, pues. Pero en la casa correcta: la del 241. De eso estoy seguro.")), new[]
                {
                    new LineaDeTestimonio("El barrio lo conozco de memoria. Los Sauces es mi ruta de siempre.", Ls(
                        L(Cardenas, "Cada perro me conoce."),
                        L(Li, "Y uno en especial, en una puerta verde."))),
                    new LineaDeTestimonio("Recuerdo bien la casa: puerta verde, dos pisos. Así lo anoté.", Ls(
                        L(Cardenas, "Verde y de dos pisos. Lo escribí en la cédula, mírenla."),
                        L(G, "¿Alguien fotografió la casa del cliente?")), "fachada", Ls(
                        L(G, "Foto de la casa del cliente, el 241: puerta azul, un solo piso."),
                        L(Li, "La puerta verde de dos pisos es la del 214. La de la vecina."),
                        L(V, "Testigo, o el 241 se pintó solo, o usted estuvo en otra casa."))),
                    new LineaDeTestimonio("Siempre verifico el número antes de tocar.", Ls(
                        L(Cardenas, "Siempre. Bueno, casi siempre."))),
                }),
                new Testimonio(Cardenas, "Sobre la hoja de ruta", Ls(L(Cardenas, "Puede que me confundiera de color. Pero mi hoja de ruta dice 241. Revísenla.")), new[]
                {
                    new LineaDeTestimonio("Mis hojas de ruta son impecables. Las firma la jefa.", Ls(
                        L(Cardenas, "Impecables. Bueno, con algo de café."))),
                    new LineaDeTestimonio("En mi hoja de ruta marqué el 241, con mi visto.", Ls(
                        L(Cardenas, "241. Clarito."),
                        L(Li, "La jefa de la Central guarda las hojas de ruta. Con la declaración de la vecina, nos la dio.")), "hojaruta", Ls(
                        L(G, "Hoja de ruta del lunes 3: «Jr. Los Sauces 214 — entregado». Con su visto."),
                        L(Cardenas, "Eh… el 1 y el 4 se parecen cuando uno va en moto."),
                        L(V, "No se parecen, testigo. Siga."))),
                    new LineaDeTestimonio("Yo no tengo nada que esconder.", Ls(
                        L(Cardenas, "Nada. Mi casillero está abierto para quien quiera."),
                        L(Li, "Lo sabemos."))),
                }),
                new Testimonio(Cardenas, "Sobre el sobre", Ls(L(Cardenas, "¡Está bien, fue en el 214! Pero da igual: la vecina se lo pasó ese mismo lunes. Plazo vencido.")), new[]
                {
                    new LineaDeTestimonio("Entre vecinos todo se sabe en el día.", Ls(
                        L(Cardenas, "En Los Sauces, si alguien estornuda, la cuadra entera dice «salud»."))),
                    new LineaDeTestimonio("La vecina le dio el sobre al señor ese mismo lunes, en la tarde.", Ls(
                        L(Cardenas, "Seguro que sí. Las vecinas son rápidas."),
                        L(G, "¿Y si la vecina ni siquiera estaba en la ciudad ese lunes?")), "declaracion", Ls(
                        L(G, "Declaración firmada de Doña Pocha: el lunes 3 viajó a la sierra y le dio el sobre al cliente el miércoles 12."),
                        L(Li, "El cliente recibió la notificación el miércoles 12. Desde ahí se cuenta el plazo."),
                        L(V, "Con el feriado del viernes 14, la apelación del lunes 17 está dentro de plazo. Anotado."))),
                    new LineaDeTestimonio("Así que el plazo corrió normal desde el lunes 3.", Ls(
                        L(Cardenas, "Normal, normalito."),
                        L(Li, "El vademécum dice otra cosa: el plazo corre desde que el notificado la recibe."))),
                }),
                new Testimonio(Cardenas, "Sobre las metas", Ls(L(Cardenas, "Yo hago mi trabajo, doctora. Si me apuro es porque soy eficiente, no porque me obliguen.")), new[]
                {
                    new LineaDeTestimonio("Nadie me pone metas. Notifico con calma, casa por casa.", Ls(
                        L(Cardenas, "Con calma. Como un monje."),
                        L(Li, "Un monje con ochenta sobres y casco de moto.")), "planilla", Ls(
                        L(G, "Planilla de metas de su casillero: ochenta cédulas diarias y descuento por cada una no entregada."),
                        L(Li, "Y el visto bueno tiene el sello del Archivo Central."),
                        L(Cardenas, "…Si no llego a ochenta, no cobro completo. Tengo dos hijos, doctora."),
                        L(V, "Lo entiendo, testigo. Pero las metas no pueden notificar por la gente."))),
                    new LineaDeTestimonio("Ochenta al día es lo normal… digo, lo que sea.", Ls(
                        L(Cardenas, "No dije ochenta. ¿Dije ochenta?"))),
                    new LineaDeTestimonio("Yo solo quiero cobrar completo.", Ls(
                        L(G, "Como todos. Pero no a costa del plazo de otro."))),
                }),
            },
            victoria: Ls(
                L(V, "La cédula del lunes 3 se dejó en otro domicilio y no surtió efecto. El cliente recibió la notificación el miércoles 12."),
                L(V, "Contado el plazo desde entonces, y sin el feriado judicial, la apelación del lunes 17 se presentó a tiempo. Se concede."),
                L(C, "¡Doctores! Le voy a contar a mi mamá. Bueno, ya lo sabe; vino a la audiencia."),
                L(G, "Un plazo bien contado vale más que un buen discurso."),
                L(Li, "Dos casos, dos sellos del Archivo Central. Ese archivo no archiva: ordena.")),
            derrota: Ls(
                L(V, "No se ha acreditado que la notificación fuera defectuosa. Se mantiene el rechazo. Se levanta la audiencia."),
                L(C, "¿Y mi mamá qué va a decir?"),
                L(G, "Que volvamos a intentarlo. La casa del 214 sigue ahí, y su puerta sigue siendo verde."),
                L(Li, "Revisemos el expediente con calma. Cada mentira tenía su prueba.")),
            teoria: new TeoriaDelCaso(".",
                new Hueco("El lunes 3 el notificador dejó la cédula en ", 1,
                    new Opcion("el 241, la casa del cliente", "cedula"), new Opcion("el 214, la casa de la vecina", "hojaruta"), new Opcion("la Mesa de Partes"), new Opcion("la Central de Notificaciones", "meta")),
                new Hueco(" y anotó que la recibió ", 2,
                    new Opcion("el cliente en persona"), new Opcion("la señora Pérez, su esposa", "cedula"), new Opcion("una esposa que no existe", "soltero"), new Opcion("la mamá del cliente", "vecina")),
                new Hueco(". El cliente recibió el sobre el ", 0,
                    new Opcion("miércoles 12", "declaracion"), new Opcion("lunes 3", "cedula"), new Opcion("viernes 14", "feriado"), new Opcion("lunes 17", "rechazo")),
                new Hueco(". Como el plazo es de 5 días hábiles y el ", 1,
                    new Opcion("lunes 17", "rechazo"), new Opcion("viernes 14", "feriado"), new Opcion("martes 18"), new Opcion("miércoles 12", "declaracion")),
                new Hueco(" fue feriado judicial, la apelación vencía el ", 3,
                    new Opcion("lunes 10", "cedula"), new Opcion("martes 18"), new Opcion("miércoles 19", "declaracion"), new Opcion("jueves 20", "feriado"))),
            vademecum: new[]
            {
                new EntradaDeVademecum("Plazo para apelar una sentencia", "5 días hábiles, contados desde el día siguiente a la notificación válida. Sábados, domingos y feriados judiciales no cuentan."),
                new EntradaDeVademecum("Notificación en el domicilio", "La cédula se entrega en el domicilio del notificado y se anota quién la recibe, su relación con el notificado y cómo es la casa."),
                new EntradaDeVademecum("Notificación defectuosa", "La cédula dejada en otro domicilio no surte efecto. El plazo corre desde que el notificado la recibe de verdad."),
                new EntradaDeVademecum("Calendario", "En el mes del caso, el lunes 3 y el lunes 10 son lunes; el miércoles 12, miércoles. Los feriados judiciales se publican en el calendario de la Corte."),
            },
            horaDeInicio: 7);
    }
}
