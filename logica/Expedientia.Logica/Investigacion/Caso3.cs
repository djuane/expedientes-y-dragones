using Expedientia.Logica.Expedientes;

namespace Expedientia.Logica.Investigacion
{
    public static partial class CasosDeInvestigacion
    {
        public const string Salcedo = "Ing. Salcedo";
        public const string Teodora = "Doña Teodora";
        public const string Fortunato = "Don Fortunato";

        /// <summary>
        /// Caso 3: un requisito que aparece en una adenda de medianoche para que gane un solo postor.
        /// Los procedimientos de compra son de ficción de Expedientia; no explican la normativa real de contrataciones.
        /// </summary>
        public static readonly CasoDeInvestigacion BuenaProImposible = new CasoDeInvestigacion(
            "buena-pro-imposible", 3, "La buena pro imposible",
            "Una panadería pierde el contrato de los desayunos escolares por un requisito que nadie había pedido.",
            horas: 9,
            introduccion: Ls(
                L(N, "Expedientia, jueves, 8:00 a. m. La audiencia es a las 5 de la tarde. El estudio tiene nueve horas."),
                L(Teodora, "Doctores, mi panadería, El Buen Pan, le vende pan a los colegios hace ocho años. Este año nos descalificaron."),
                L(Teodora, "Dicen que mi horno tenía que tener diez años de antigüedad. ¡Tiene seis y hornea mejor que cualquiera!"),
                L(G, "El acta dice que el requisito salió de una «adenda 1». Una adenda que la señora nunca vio."),
                L(Li, "Una regla que aparece tarde y que solo cumple un postor. Ya vi este monstruo: se llama El Requisito Imposible."),
                L(G, "Busquemos cuándo apareció esa adenda, qué se había respondido antes y a quién le convenía.")),
            pruebas: new[]
            {
                new Prueba("descalificacion", "Acta de descalificación", "«El Buen Pan no acredita horno industrial con 10 años de antigüedad (adenda 1).» Firma: Ing. Salcedo, presidente del comité."),
                new Prueba("bases", "Bases originales", "La copia impresa de Doña Teodora: pide «horno industrial operativo». No dice nada de antigüedad."),
                new Prueba("portal", "Registro del portal de compras", "Adenda 1 publicada el viernes a las 23:58. Las ofertas se presentaban el lunes a las 9:00."),
                new Prueba("consultas", "Pliego de absolución de consultas", "Pregunta: «¿Se exige antigüedad mínima del horno?». Respuesta del comité: «No se exigirá antigüedad mínima». Firma: Ing. Salcedo."),
                new Prueba("impresora", "La sala de impresoras", "La Especialista Mendoza dice que Salcedo imprime todo y nunca recoge lo que imprime.", presentable: false),
                new Prueba("imperial", "Panificadora Imperial", "Don Eusebio cuenta que la única que cumplía el requisito fue Panificadora Imperial, de Don Fortunato.", presentable: false),
                new Prueba("invitacion", "Invitación al aniversario de Imperial", "«Padrino de honor: Ing. Salcedo, compadre de la casa.» Enmarcada en la panadería de Don Fortunato."),
                new Prueba("correo", "Correo impreso", "«Asegure la buena pro a Imperial antes del cierre. Use la adenda.» Remitente: Archivo Central."),
                new Prueba("garantia", "Carta de garantía «express»", "Dice que el horno de Doña Teodora tiene diez años. No tiene número, ni firma, ni fábrica. La vendió el Coimero.", viciada: true),
            },
            pruebasIniciales: new[] { "descalificacion" },
            lugares: new[]
            {
                new Lugar("estudio", "El estudio", "Sobre la mesa, el acta de descalificación y una bolsa de pan que trajo la cliente.", "fondo-mesa", new[]
                {
                    new Hallazgo("c3-estudio-gonzabio", "Repasar el caso con Gonzabio", Ls(
                        L(G, "Ocho años vendiendo pan sin quejas y la descalifican por la edad del horno. Eso no es técnica, socio, es puntería."),
                        L(G, "Necesitamos las bases de antes de la adenda. La señora seguro las imprimió.")), horas: 0),
                    new Hallazgo("c3-estudio-lion", "Leer el acta con Lion", Ls(
                        L(Li, "Tres postores. Dos descalificados por el horno. El único que cumple: Panificadora Imperial."),
                        L(Li, "Cuando un requisito deja a uno solo en carrera, no es un requisito: es una dedicatoria.")), horas: 1),
                }),
                new Lugar("panaderia", "Panadería El Buen Pan", "Huele a pan de yema. El horno, de seis años, brilla como nuevo.", "escena-cafeteria", new[]
                {
                    new Hallazgo("c3-teodora", "Pedirle a Doña Teodora sus papeles", Ls(
                        L(Teodora, "Aquí tengo las bases que bajé el primer día. Las imprimí y las subrayé, como me enseñó mi hija."),
                        L(Li, "«Horno industrial operativo.» Ni una palabra de antigüedad."),
                        L(G, "Entonces el requisito apareció después. Guardemos estas bases como oro.")), da: "bases", clave: true),
                    new Hallazgo("c3-horno", "Inspeccionar el horno", Ls(
                        L(N, "Seis años, mantenimiento al día, certificado de la fábrica pegado en la puerta."),
                        L(G, "Funciona perfecto. Lástima que no se discuta si hornea, sino cuántos años tiene. Perdimos una hora.")), horas: 1),
                }),
                new Lugar("cabina", "Sótano de soporte técnico", "Jhony, el técnico del primer caso, ahora atiende el portal de compras. «Me cambiaron de sótano», dice.", "fondo-contrataciones", new[]
                {
                    new Hallazgo("c3-portal", "Pedirle a Jhony el registro del portal", Ls(
                        L(Tecnico, "¡Doctores! ¿Otra vez ustedes? A ver… adenda 1: publicada el viernes a las 23:58."),
                        L(Tecnico, "Y las ofertas se presentaban el lunes a las 9:00. Un fin de semana para conseguir un horno de diez años. Suerte."),
                        L(Li, "El vademécum pide tres días hábiles entre la adenda y las ofertas. Aquí no hubo ni uno.")), da: "portal", clave: true),
                }),
                new Lugar("logistica", "Oficina de Logística", "Expedientes de compras hasta el techo. La Especialista Mendoza es la única que sabe dónde está cada uno.", "escena-tramite", new[]
                {
                    new Hallazgo("c3-mendoza", "Pedirle a Mendoza las consultas", Ls(
                        L(Guion.Mendoza, "¿Las consultas de los postores? Aquí están. Una pregunta justo por la antigüedad del horno."),
                        L(Guion.Mendoza, "Y la respuesta del comité: «No se exigirá antigüedad mínima». Firmada por el ingeniero Salcedo."),
                        L(G, "El comité dijo «no» por escrito y después dijo «diez años» a medianoche.")), da: "consultas", clave: true),
                    new Hallazgo("c3-mendoza-impresora", "Preguntarle a Mendoza por Salcedo", Ls(
                        L(Guion.Mendoza, "El ingeniero imprime todo, hasta los saludos de cumpleaños. Y nunca recoge nada de la impresora."),
                        L(Guion.Mendoza, "La sala de impresoras está al fondo. Yo no les dije nada."),
                        L(Li, "Lo que se imprime y no se recoge, se lee.")), da: "impresora", requiere: "consultas", clave: true),
                }),
                new Lugar("impresoras", "Sala de impresoras", "Una impresora que suena como un tractor y una bandeja que nadie vacía.", "fondo-mesa", requiere: "impresora", hallazgos: new[]
                {
                    new Hallazgo("c3-impresora", "Revisar la bandeja de la impresora", Ls(
                        L(N, "Entre saludos de cumpleaños y un menú de pollería, un correo impreso del viernes a las 22:41."),
                        L(Li, "«Asegure la buena pro a Imperial antes del cierre. Use la adenda.» Remitente: Archivo Central."),
                        L(G, "Tres casos, socio. Tres sellos del mismo archivo.")), da: "correo", clave: true),
                }),
                new Lugar("cafeteria", "Cafetería de la Municipalidad", "Don Eusebio vino de visita: «El café de aquí es peor, pero el chisme es mejor».", "escena-cafeteria", new[]
                {
                    new Hallazgo("c3-eusebio", "Tomar un café con Don Eusebio", Ls(
                        L(E, "¿La licitación del pan? La ganó Panificadora Imperial, de Don Fortunato. El único con un horno de diez años."),
                        L(E, "Y en su aniversario, ¿quién cree que fue el padrino? Vaya a su panadería y mire la pared."),
                        L(Li, "Las panaderías enmarcan todo. Hasta lo que no deberían.")), da: "imperial", clave: true),
                    new Hallazgo("c3-coimero", "Escuchar al señor amable de la cafetería", Ls(
                        L(K, "Doctor, ¿diez años de horno? Le consigo una carta de garantía que diga veinte. «Express», sin preguntas."),
                        L(N, "El estudio acepta el papel. Doña Teodora lo mira y niega con la cabeza."),
                        L(Teodora, "Mi horno tiene seis años y no me avergüenzo. No quiero ganar con mentiras, doctor.")), da: "garantia", atajo: true),
                }),
                new Lugar("imperial", "Panificadora Imperial", "Un horno de diez años, vitrinas doradas y una pared llena de cuadros.", "escena-libreria", requiere: "imperial", hallazgos: new[]
                {
                    new Hallazgo("c3-fortunato", "Saludar a Don Fortunato y mirar la pared", Ls(
                        L(Fortunato, "¡Bienvenidos! ¿Pan de yema? Hoy está a mitad de precio, para celebrar el contrato."),
                        L(N, "En la pared, enmarcada: «Aniversario de Panificadora Imperial. Padrino de honor: Ing. Salcedo, compadre de la casa»."),
                        L(Li, "Le tomo una foto a la invitación, si no le molesta. Es que el marco está precioso.")), da: "invitacion", clave: true),
                }),
            },
            pretensiones: new[]
            {
                new Pretension("Que el juzgado le dé directamente la buena pro a El Buen Pan.", false, Ls(
                    L(Li, "El juzgado no reemplaza al comité. Lo que pedimos es que el proceso se haga bien, no que nos lo regalen."),
                    L(V, "Doctor, no soy comité de selección. Lo tendré presente."))),
                new Pretension("Que se cancele todo el proceso y no se compre pan para los colegios.", false, Ls(
                    L(G, "¿Y los desayunos de los niños? Eso no le sirve a nadie, ni a nuestra cliente."),
                    L(V, "Curioso pedido para una panadera. Lo tendré presente."))),
                new Pretension("Que se declare nula la descalificación y se vuelva a evaluar con las bases originales y las consultas absueltas, sin la adenda.", true, Ls(
                    L(G, "Eso. Que se compita con las reglas que todos conocían. Si el pan es bueno, gana solo."))),
            },
            antesDeLaAudiencia: Ls(
                L(N, "5:00 p. m. Sala de audiencias. La Doctora Valdivia tiene una bolsa de pan de yema que nadie sabe quién trajo."),
                L(V, "El estudio impugna la descalificación de El Buen Pan. Llamo al presidente del comité de selección."),
                L(Li, "El ingeniero va a hablar con números. Respondan con papeles.")),
            testimonios: new[]
            {
                new Testimonio(Salcedo, "Sobre el requisito", Ls(L(Salcedo, "El comité actuó con total transparencia, señora jueza. Todo está en las bases.")), new[]
                {
                    new LineaDeTestimonio("Las reglas son iguales para todos los postores.", Ls(
                        L(Salcedo, "Iguales. Es el principio de todo proceso."),
                        L(G, "Iguales para todos los que tengan un horno de diez años."))),
                    new LineaDeTestimonio("Desde el primer día, las bases exigieron un horno con diez años de antigüedad.", Ls(
                        L(Salcedo, "Desde el primer día. Está escrito."),
                        L(Li, "Doña Teodora imprimió las bases el primer día. ¿Qué decían?")), "bases", Ls(
                        L(G, "Bases originales, impresas el primer día: «horno industrial operativo». Ni una palabra de antigüedad."),
                        L(Salcedo, "Eh… el requisito se precisó después."),
                        L(V, "Entonces no estaba «desde el primer día», ingeniero. Corrija."))),
                    new LineaDeTestimonio("La panadería de la señora sencillamente no cumplía.", Ls(
                        L(Teodora, "¡Mi horno funciona mejor que el suyo!"),
                        L(V, "Orden en la sala."))),
                }),
                new Testimonio(Salcedo, "Sobre la adenda", Ls(L(Salcedo, "Se precisó en una adenda. Es normal aclarar las bases durante el proceso.")), new[]
                {
                    new LineaDeTestimonio("Quien no revisa el portal, no compite. Así de simple.", Ls(
                        L(Salcedo, "El portal está abierto las veinticuatro horas."),
                        L(Li, "Sobre todo a las 23:58."))),
                    new LineaDeTestimonio("La adenda se publicó el miércoles, con tiempo de sobra.", Ls(
                        L(Salcedo, "El miércoles. Lo recuerdo porque había partido."),
                        L(Li, "El portal guarda la fecha exacta de cada publicación. Jhony nos la dio.")), "portal", Ls(
                        L(G, "Registro del portal: la adenda 1 se publicó el viernes a las 23:58. Las ofertas eran el lunes a las 9:00."),
                        L(Li, "Un fin de semana para conseguir un horno de diez años. Y el vademécum pide tres días hábiles."),
                        L(V, "El partido sería el miércoles, ingeniero. La adenda, no."))),
                    new LineaDeTestimonio("Todos los postores la vieron a tiempo.", Ls(
                        L(Salcedo, "Todos. Bueno, uno seguro."))),
                }),
                new Testimonio(Salcedo, "Sobre las consultas", Ls(L(Salcedo, "Aunque se publicara tarde, todos sabían que la antigüedad del horno era importante.")), new[]
                {
                    new LineaDeTestimonio("Respondemos cientos de consultas. No se puede recordar todo.", Ls(
                        L(Salcedo, "Cientos. Algunas muy creativas."))),
                    new LineaDeTestimonio("El comité nunca dijo que la antigüedad no importaba.", Ls(
                        L(Salcedo, "Nunca. Sería absurdo."),
                        L(G, "Las consultas se responden por escrito y quedan en Logística.")), "consultas", Ls(
                        L(G, "Pliego de absolución de consultas: «No se exigirá antigüedad mínima». Con su firma, ingeniero."),
                        L(Li, "Y lo que el comité responde en las consultas forma parte de las bases. Lo dice el vademécum."),
                        L(V, "Su firma dice «no», ingeniero, y su adenda dice «diez años». Elija una."))),
                    new LineaDeTestimonio("Si alguien preguntó, seguro se le respondió bien.", Ls(
                        L(Salcedo, "Bien y a tiempo. Como todo lo que hago."),
                        L(Li, "Eso último ya lo vimos."))),
                }),
                new Testimonio(Salcedo, "Sobre los postores", Ls(L(Salcedo, "¡Hubo un cambio de criterio, sí! Pero técnico, imparcial. Yo no favorezco a nadie.")), new[]
                {
                    new LineaDeTestimonio("Imperial ganó porque su horno es el más antiguo de la ciudad.", Ls(
                        L(Salcedo, "Diez años. Un horno con experiencia."),
                        L(G, "Los hornos no tienen experiencia, ingeniero. Tienen compadres."))),
                    new LineaDeTestimonio("Yo no conozco a nadie de Panificadora Imperial.", Ls(
                        L(Salcedo, "A nadie. Ni de vista."),
                        L(Li, "En Imperial enmarcan todo. Lo vimos.")), "invitacion", Ls(
                        L(G, "Invitación enmarcada en Panificadora Imperial: «Padrino de honor: Ing. Salcedo, compadre de la casa»."),
                        L(Salcedo, "Ese… es otro Salcedo."),
                        L(V, "¿Otro ingeniero Salcedo, compadre de la casa? Con un vínculo así, ingeniero, usted debía apartarse del comité."))),
                    new LineaDeTestimonio("Mi único compromiso es con la institución.", Ls(
                        L(Salcedo, "Y con el pan de calidad."))),
                }),
                new Testimonio(Salcedo, "Sobre las órdenes", Ls(L(Salcedo, "Fortunato es mi compadre, sí. Pero la decisión fue solo mía. Nadie me ordenó nada.")), new[]
                {
                    new LineaDeTestimonio("Yo no recibo correos raros. Mi bandeja está limpia.", Ls(
                        L(Salcedo, "Limpia. Borro todo."),
                        L(Li, "La bandeja del correo, quizás. La de la impresora, no."))),
                    new LineaDeTestimonio("Nadie de fuera me dio instrucciones. El comité decide solo.", Ls(
                        L(Salcedo, "Solo. Independiente. Autónomo."),
                        L(G, "Mendoza dijo que usted imprime todo y no recoge nada.")), "correo", Ls(
                        L(G, "Correo impreso en su impresora, viernes 22:41: «Asegure la buena pro a Imperial antes del cierre. Use la adenda»."),
                        L(Li, "Remitente: Archivo Central. La adenda se publicó una hora y diecisiete minutos después."),
                        L(Salcedo, "Yo… yo solo cumplía órdenes de arriba."),
                        L(V, "Entonces no decidía solo, ingeniero. Basta."))),
                    new LineaDeTestimonio("Pregúntenle al comité completo, si quieren.", Ls(
                        L(Salcedo, "Los otros dos miembros estaban de vacaciones. Pero firmaron."),
                        L(G, "Firmar de vacaciones. Otro talento."))),
                }),
            },
            victoria: Ls(
                L(V, "La adenda se publicó fuera de tiempo, contradijo las consultas absueltas y la firmó un presidente que debía apartarse."),
                L(V, "Se declara nula la descalificación. El proceso vuelve a evaluarse con las bases originales y las consultas. Se remiten copias a control."),
                L(Teodora, "¡Doctores! Pan de yema gratis para el estudio hasta fin de año."),
                L(G, "Con esa paga sí acepto honorarios en especie."),
                L(Li, "Tres casos y una sola firma detrás: el Archivo Central. Socio, mañana bajamos al sótano.")),
            derrota: Ls(
                L(V, "El estudio no ha acreditado que la descalificación fuera irregular. Se mantiene. Se levanta la audiencia."),
                L(Teodora, "Bueno, doctores. El pan se hace igual, con o sin contrato."),
                L(G, "No se rinda, señora. Volvemos con el expediente completo."),
                L(Li, "Cada mentira del ingeniero tenía un papel que la desmentía. Solo hay que encontrarlos a tiempo.")),
            teoria: new TeoriaDelCaso(".",
                new Hueco("Las bases originales pedían un horno ", 2,
                    new Opcion("con diez años de antigüedad", "descalificacion"), new Opcion("importado"), new Opcion("operativo, sin antigüedad mínima", "bases"), new Opcion("con garantía de fábrica", "garantia")),
                new Hueco(". El requisito de los diez años apareció en una adenda publicada el ", 0,
                    new Opcion("viernes a las 23:58", "portal"), new Opcion("miércoles, con tiempo"), new Opcion("lunes a las 9:00", "portal")),
                new Hueco(", aunque el comité ya había respondido en las consultas que ", 1,
                    new Opcion("el horno debía ser nuevo"), new Opcion("no se exigiría antigüedad mínima", "consultas"), new Opcion("la antigüedad era obligatoria", "descalificacion")),
                new Hueco(". Salcedo favoreció a Imperial porque es ", 2,
                    new Opcion("el mejor postor"), new Opcion("un proveedor con experiencia", "imperial"), new Opcion("compadre de su dueño", "invitacion")),
                new Hueco(", y la orden de usar la adenda vino de ", 1,
                    new Opcion("la Especialista Mendoza", "consultas"), new Opcion("el Archivo Central", "correo"), new Opcion("Doña Teodora"), new Opcion("Don Fortunato", "invitacion"))),
            vademecum: new[]
            {
                new EntradaDeVademecum("Bases del proceso", "Son las reglas de la compra. Todos los postores compiten con las mismas bases, publicadas en el portal."),
                new EntradaDeVademecum("Adendas", "Una adenda puede cambiar las bases, pero debe publicarse al menos 3 días hábiles antes de la presentación de ofertas."),
                new EntradaDeVademecum("Absolución de consultas", "Lo que el comité responde a las consultas de los postores forma parte de las bases y obliga al comité."),
                new EntradaDeVademecum("Imparcialidad del comité", "Quien tenga parentesco, compadrazgo o negocios con un postor debe apartarse del comité."),
            });
    }
}
