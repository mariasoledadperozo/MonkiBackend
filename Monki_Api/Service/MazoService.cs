using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Monki_Api.Data;
using Monki_Api.Dto;
using Monki_Api.Enums;
using Monki_Api.Models;

namespace Monki_Api.Service
{
    public class MazoService
    {
        private readonly MonkiContext _db;

        public MazoService()
        {
        }

        public MazoService(MonkiContext db)
        {
            _db = db;
        }

        [Authorize]
        public async Task<ResponseDto<MazoModel>> AddMazoByDefault(string usuarioId, string mazoElegido)
        {
            var usuario = await _db.Usuarios.FindAsync(usuarioId);
            if (usuario == null)
            {
                return new ResponseDto<MazoModel>
                {
                    objeto = null,
                    mensaje = Mensajes.UsuarioNoEncontrado.getMensaje(),
                    funciono = false
                };
            }

            var mazo = new MazoModel
            {
                usuario = usuarioId,
                nombre = mazoElegido,
                descripcion = "Recuerda que este mazo es de prueba y los datos no están escogidos con cuidado"
            };

            _db.Mazos.Add(mazo);
            await _db.SaveChangesAsync(); 

            var tarjetas = new List<TarjetaModel>();

            switch (mazoElegido)
            {
                case "BOE":
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es el BOE?", reverso = "El Boletín Oficial del Estado, diario oficial del Estado español donde se publican leyes, disposiciones y actos administrativos." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Con qué frecuencia se publica el BOE?", reverso = "Todos los días del año excepto domingos." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué organismo gestiona el BOE?", reverso = "La Agencia Estatal Boletín Oficial del Estado, adscrita al Ministerio de la Presidencia." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Cuándo entra en vigor una ley si no dice nada?", reverso = "A los 20 días de su publicación en el BOE (vacatio legis)." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es la vacatio legis?", reverso = "Periodo entre la publicación de una norma en el BOE y su entrada en vigor. Por defecto son 20 días." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es una ley orgánica?", reverso = "Norma que requiere mayoría absoluta del Congreso. Regula derechos fundamentales, estatutos de autonomía y régimen electoral." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es una ley ordinaria?", reverso = "Norma aprobada por mayoría simple en las Cortes Generales para materias no reservadas a ley orgánica." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es un Real Decreto-Ley?", reverso = "Norma con rango de ley dictada por el Gobierno en casos de extraordinaria y urgente necesidad. Debe ser convalidada por el Congreso en 30 días." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es un Real Decreto Legislativo?", reverso = "Norma con rango de ley dictada por el Gobierno mediante delegación expresa de las Cortes para refundir o desarrollar textos legales." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es un Real Decreto?", reverso = "Norma reglamentaria dictada por el Consejo de Ministros o el Presidente del Gobierno. Rango inferior a la ley." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es una Orden Ministerial?", reverso = "Disposición dictada por un Ministro dentro de su competencia. Rango inferior al Real Decreto." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es el principio de jerarquía normativa?", reverso = "Las normas de rango inferior no pueden contradecir a las de rango superior. Recogido en el art. 9.3 de la Constitución." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es el principio de publicidad normativa?", reverso = "Las normas deben publicarse oficialmente para ser válidas y exigibles. Art. 9.3 CE." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué artículo de la CE recoge el Estado de Derecho?", reverso = "El artículo 1.1 CE: España se constituye en un Estado social y democrático de Derecho." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Cuántos títulos tiene la Constitución Española de 1978?", reverso = "10 títulos, un Título Preliminar, y disposiciones adicionales, transitorias, derogatoria y final." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué regula el Título I de la CE?", reverso = "Los derechos y deberes fundamentales de los españoles." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es el Tribunal Constitucional?", reverso = "Órgano que garantiza la supremacía de la Constitución. Resuelve recursos de inconstitucionalidad y amparo." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es el recurso de amparo?", reverso = "Recurso ante el Tribunal Constitucional para proteger derechos fundamentales vulnerados por poderes públicos." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es la Ley 39/2015?", reverso = "Ley del Procedimiento Administrativo Común de las Administraciones Públicas. Regula la relación del ciudadano con la Administración." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es la Ley 40/2015?", reverso = "Ley de Régimen Jurídico del Sector Público. Regula la organización y funcionamiento interno de las Administraciones Públicas." });
                    break;

                case "PermisoB":
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Velocidad máxima en autopista?", reverso = "120 km/h para turismos." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Velocidad máxima en autovía?", reverso = "120 km/h para turismos." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Velocidad máxima en carretera convencional?", reverso = "90 km/h." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Velocidad máxima en ciudad?", reverso = "50 km/h con carácter general. 30 km/h en calles de un carril por sentido." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Tasa máxima de alcohol para conductores generales?", reverso = "0,25 mg/l en aire espirado o 0,5 g/l en sangre." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Tasa máxima de alcohol para noveles y profesionales?", reverso = "0,15 mg/l en aire espirado o 0,3 g/l en sangre." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Cuántos puntos tiene el carnet ordinario?", reverso = "12 puntos." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Cuántos puntos tienen los conductores noveles?", reverso = "8 puntos durante los primeros 3 años." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué indica un triángulo rojo?", reverso = "Señal de peligro. Advierte de un riesgo próximo." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué indica un círculo rojo?", reverso = "Señal de prohibición o restricción." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué indica un círculo azul?", reverso = "Señal de obligación." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué indica un cuadrado o rectángulo azul?", reverso = "Señal de indicación o informativa." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Quién tiene prioridad en una rotonda?", reverso = "Los vehículos que circulan dentro de la rotonda tienen prioridad sobre los que entran." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es el aquaplaning?", reverso = "Pérdida de adherencia del neumático por una capa de agua entre la rueda y el asfalto." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Cuándo se usan las luces de emergencia?", reverso = "Cuando el vehículo supone un peligro, en retenciones o al detenerse en lugar de riesgo." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Profundidad mínima del dibujo del neumático?", reverso = "1,6 mm." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es la ITV?", reverso = "Inspección Técnica de Vehículos. Control periódico obligatorio para verificar que el vehículo está en condiciones seguras." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué indica una línea continua en calzada?", reverso = "Prohibición de cambiar de carril o invadir el sentido contrario." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Cuándo se puede adelantar por la derecha?", reverso = "Solo cuando el vehículo de delante vaya a girar a la izquierda o en atascos donde el carril derecho avanza más." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué hacer si te deslumbra un vehículo de frente?", reverso = "Reducir velocidad y mirar al borde derecho de la calzada sin mirar directamente a las luces." });
                    break;

                case "InglesPAU":
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "Although", reverso = "Aunque (contraste). Ej: Although it was raining, we went out." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "Nevertheless", reverso = "Sin embargo, no obstante. Ej: It was hard. Nevertheless, we succeeded." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "Furthermore", reverso = "Además, es más. Ej: Furthermore, the results were positive." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "However", reverso = "Sin embargo. Ej: It was expensive. However, we bought it." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "Therefore", reverso = "Por tanto. Ej: It was late, therefore we left." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "Moreover", reverso = "Además, incluso. Ej: Moreover, the price was affordable." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "Consequently", reverso = "En consecuencia. Ej: He didn't study. Consequently, he failed." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "In spite of / Despite", reverso = "A pesar de. Van seguidos de sustantivo o gerundio. Ej: Despite the rain, we went out." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "On the other hand", reverso = "Por otro lado. Ej: On the other hand, some people disagree." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "As a result", reverso = "Como resultado. Ej: It rained heavily. As a result, the match was cancelled." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Estructura del First Conditional?", reverso = "If + present simple, will + infinitive. Ej: If it rains, I will stay home." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Estructura del Second Conditional?", reverso = "If + past simple, would + infinitive. Ej: If I had money, I would travel." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Estructura del Third Conditional?", reverso = "If + past perfect, would have + past participle. Ej: If I had studied, I would have passed." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Diferencia entre since y for?", reverso = "Since indica punto de inicio (since 2010). For indica duración (for three years)." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es el Present Perfect?", reverso = "Have/has + past participle. Acción pasada con relevancia presente. Ej: I have finished my homework." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es la voz pasiva?", reverso = "Subject + to be + past participle. Ej: The book was written by Cervantes." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es el reported speech?", reverso = "Estilo indirecto. Se retrocede un tiempo verbal. Ej: I am tired → She said she was tired." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es un relative clause?", reverso = "Oración de relativo. Who (personas), which (cosas), where (lugar). Ej: The man who called you is here." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Diferencia entre make y do?", reverso = "Make: crear o producir (make a cake, make a decision). Do: realizar una actividad (do homework, do exercise)." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es el gerundio en inglés?", reverso = "Verbo + ing usado como sustantivo o tras ciertas expresiones. Ej: Swimming is healthy. I enjoy reading." });
                    break;

                case "ProgDAM1":
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es la herencia en POO?", reverso = "Mecanismo por el que una clase hija adquiere atributos y métodos de una clase padre." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es el polimorfismo?", reverso = "Capacidad de un método de comportarse de forma diferente según el objeto que lo invoca." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es una clase abstracta?", reverso = "Clase que no se puede instanciar. Define métodos que las subclases deben implementar." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es una interfaz?", reverso = "Contrato que define métodos que una clase debe implementar sin definir su lógica interna." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es la encapsulación?", reverso = "Principio que oculta los detalles internos de una clase y solo expone lo necesario mediante métodos públicos." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es un constructor?", reverso = "Método especial que se ejecuta al crear un objeto e inicializa sus atributos." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es una excepción?", reverso = "Error en tiempo de ejecución que interrumpe el flujo normal del programa. Se gestiona con try/catch." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Diferencia entre == e .equals()?", reverso = "== compara referencias (si apuntan al mismo objeto). equals() compara el contenido." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es un método estático?", reverso = "Método que pertenece a la clase, no a una instancia. Se llama sin crear un objeto." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es la sobrecarga de métodos?", reverso = "Definir varios métodos con el mismo nombre pero distintos parámetros en la misma clase." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es la sobreescritura de métodos?", reverso = "Una clase hija redefine un método heredado del padre para cambiar su comportamiento." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es un bucle for-each?", reverso = "Bucle que recorre todos los elementos de una colección sin necesitar índice. Ej: for(int n : lista)" });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es la recursividad?", reverso = "Técnica donde un método se llama a sí mismo para resolver un problema dividiéndolo en casos más pequeños." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es un HashMap?", reverso = "Estructura de datos que almacena pares clave-valor. Permite acceso rápido por clave." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Diferencia entre List y Set?", reverso = "List permite duplicados y mantiene orden. Set no permite duplicados." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es un modificador de acceso?", reverso = "Palabra clave que controla la visibilidad: public, private, protected." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es el garbage collector?", reverso = "Mecanismo automático que libera memoria eliminando objetos sin referencias activas." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es el patrón MVC?", reverso = "Model-View-Controller. Separa lógica de negocio (Model), interfaz (View) y control del flujo (Controller)." });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es una lambda en Java?", reverso = "Función anónima que permite pasar comportamiento como parámetro. Ej: lista.forEach(x -> System.out.println(x));" });
                    tarjetas.Add(new TarjetaModel { mazoId = mazo.Id, frente = "¿Qué es el patrón Singleton?", reverso = "Patrón de diseño que garantiza que una clase tiene una única instancia y proporciona un punto de acceso global a ella." });
                    break;

                default:
                    return new ResponseDto<MazoModel>
                    {
                        objeto = null,
                        mensaje = "Mazo no existe",
                        funciono = false
                    };
            }

            _db.Tarjetas.AddRange(tarjetas);
            await _db.SaveChangesAsync();

            return new ResponseDto<MazoModel>
            {
                objeto = mazo,
                mensaje = Mensajes.MazoCreado.getMensaje(),
                funciono = true
            };
        }
    }
}