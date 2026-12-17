using Microsoft.AspNetCore.Mvc;
using TarotEpico.Models;

namespace TarotEpico.Controllers
{
    public class TarotController : Controller
    {
        private static readonly List<TarotCard> MajorArcana = new()
        {
            new() { Id = 0, Numeral = "0", Name = "El Loco", Symbol = "🌀", Element = "Aire", AuraColor = "#38bdf8",
                UprightMeaning = "Nuevos comienzos, fe ciega, salto al vacío y libertad absoluta.",
                ReversedMeaning = "Imprudencia, estancamiento, miedo al cambio o caos sin rumbo." },
            new() { Id = 1, Numeral = "I", Name = "El Mago", Symbol = "⚡", Element = "Aire", AuraColor = "#a855f7",
                UprightMeaning = "Manifestación, dominio de recursos, ingenio y poder creador.",
                ReversedMeaning = "Manipulación, talento desperdiciado, ilusión o engaño." },
            new() { Id = 2, Numeral = "II", Name = "La Sacerdotisa", Symbol = "🌙", Element = "Agua", AuraColor = "#6366f1",
                UprightMeaning = "Intuición profunda, misterios ocultos y sabiduría silenciosa.",
                ReversedMeaning = "Secretos revelados, desconexión interior o verdades ignoradas." },
            new() { Id = 3, Numeral = "III", Name = "La Emperatriz", Symbol = "👑", Element = "Tierra", AuraColor = "#ec4899",
                UprightMeaning = "Abundancia, fertilidad creativa, belleza y protección.",
                ReversedMeaning = "Dependencia, bloqueo creativo o descuido personal." },
            new() { Id = 4, Numeral = "IV", Name = "El Emperador", Symbol = "🏛️", Element = "Fuego", AuraColor = "#ef4444",
                UprightMeaning = "Autoridad, estructura, disciplina y control estratégico.",
                ReversedMeaning = "Tiranía, rigidez excesiva o falta de límites." },
            new() { Id = 5, Numeral = "V", Name = "El Hierofante", Symbol = "🗝️", Element = "Tierra", AuraColor = "#eab308",
                UprightMeaning = "Tradición, guía espiritual, conocimiento sagrado y pactos.",
                ReversedMeaning = "Rebeldía, dogmas rotos y búsqueda de un camino propio." },
            new() { Id = 6, Numeral = "VI", Name = "Los Enamorados", Symbol = "💞", Element = "Aire", AuraColor = "#f43f5e",
                UprightMeaning = "Unión, armonía, afinidad del alma y decisiones cruciales.",
                ReversedMeaning = "Desequilibrio, conflicto interno o una elección postergada." },
            new() { Id = 7, Numeral = "VII", Name = "El Carro", Symbol = "⚔️", Element = "Agua", AuraColor = "#0ea5e9",
                UprightMeaning = "Victoria, determinación imparable y avance triunfal.",
                ReversedMeaning = "Pérdida de control, agresión o dirección equivocada." },
            new() { Id = 8, Numeral = "VIII", Name = "La Fuerza", Symbol = "🦁", Element = "Fuego", AuraColor = "#f97316",
                UprightMeaning = "Coraje, compasión, dominio interior y resistencia.",
                ReversedMeaning = "Duda, debilidad temporal o pasiones descontroladas." },
            new() { Id = 9, Numeral = "IX", Name = "El Ermitaño", Symbol = "🕯️", Element = "Tierra", AuraColor = "#94a3b8",
                UprightMeaning = "Introspección, búsqueda de la verdad y luz en la oscuridad.",
                ReversedMeaning = "Aislamiento excesivo, soledad no deseada o evasión." },
            new() { Id = 10, Numeral = "X", Name = "La Rueda de la Fortuna", Symbol = "☸️", Element = "Fuego", AuraColor = "#d946ef",
                UprightMeaning = "Destino, cambio de ciclo, golpe de suerte y evolución.",
                ReversedMeaning = "Mala racha, resistencia al cambio o fuerzas externas adversas." },
            new() { Id = 11, Numeral = "XI", Name = "La Justicia", Symbol = "⚖️", Element = "Aire", AuraColor = "#14b8a6",
                UprightMeaning = "Verdad, causa y efecto, equidad y karma justo.",
                ReversedMeaning = "Injusticia, deshonestidad o evasión de responsabilidades." },
            new() { Id = 12, Numeral = "XII", Name = "El Colgado", Symbol = "⏳", Element = "Agua", AuraColor = "#06b6d4",
                UprightMeaning = "Pausa necesaria, nueva perspectiva y sacrificio consciente.",
                ReversedMeaning = "Estancamiento inútil, indecisión o resistencia a soltar." },
            new() { Id = 13, Numeral = "XIII", Name = "La Muerte", Symbol = "💀", Element = "Agua", AuraColor = "#dc2626",
                UprightMeaning = "Transformación radical, final de una era y renacimiento.",
                ReversedMeaning = "Miedo a lo inevitable, apego al pasado o cambio lento." },
            new() { Id = 14, Numeral = "XIV", Name = "La Templanza", Symbol = "⚗️", Element = "Fuego", AuraColor = "#10b981",
                UprightMeaning = "Equilibrio, alquimia interior, paciencia y moderación.",
                ReversedMeaning = "Excesos, impaciencia y falta de armonía." },
            new() { Id = 15, Numeral = "XV", Name = "El Diablo", Symbol = "⛓️", Element = "Tierra", AuraColor = "#991b1b",
                UprightMeaning = "Tentación, ataduras, sombra interior y deseo intenso.",
                ReversedMeaning = "Liberación, ruptura de cadenas y toma de conciencia." },
            new() { Id = 16, Numeral = "XVI", Name = "La Torre", Symbol = "🌩️", Element = "Fuego", AuraColor = "#facc15",
                UprightMeaning = "Caída repentina, revelación brutal y destrucción de lo falso.",
                ReversedMeaning = "Desastre evitado, cambio interno silencioso o miedo al colapso." },
            new() { Id = 17, Numeral = "XVII", Name = "La Estrella", Symbol = "✨", Element = "Aire", AuraColor = "#7dd3fc",
                UprightMeaning = "Esperanza, inspiración divina, sanación y calma.",
                ReversedMeaning = "Desánimo, pérdida de fe o expectativas rotas." },
            new() { Id = 18, Numeral = "XVIII", Name = "La Luna", Symbol = "🌘", Element = "Agua", AuraColor = "#818cf8",
                UprightMeaning = "Ilusiones, sueños profundos, subconsciente e incertidumbre.",
                ReversedMeaning = "Claridad que emerge, fin de la confusión o miedos superados." },
            new() { Id = 19, Numeral = "XIX", Name = "El Sol", Symbol = "☀️", Element = "Fuego", AuraColor = "#fbbf24",
                UprightMeaning = "Éxito radiante, vitalidad, alegría pura y verdad absoluta.",
                ReversedMeaning = "Optimismo nublado, retraso temporal o exceso de ego." },
            new() { Id = 20, Numeral = "XX", Name = "El Juicio", Symbol = "📯", Element = "Fuego", AuraColor = "#f59e0b",
                UprightMeaning = "Despertar, llamado superior, redención y renacer definitivo.",
                ReversedMeaning = "Autocrítica dura, negar el llamado o remordimientos." },
            new() { Id = 21, Numeral = "XXI", Name = "El Mundo", Symbol = "🌌", Element = "Tierra", AuraColor = "#c084fc",
                UprightMeaning = "Culminación épica, maestría, totalidad y cierre de un gran ciclo.",
                ReversedMeaning = "Cierre incompleto, atajos que no funcionan o falta de clausura." }
        };

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Draw(int count = 3)
        {
            count = Math.Clamp(count, 1, 3);
            string[] positions = count == 1
                ? new[] { "El Destino" }
                : new[] { "Pasado", "Presente", "Futuro" };

            var selected = MajorArcana
                .OrderBy(_ => Random.Shared.Next())
                .Take(count)
                .Select((card, index) => new DrawnCardResult
                {
                    Card = card,
                    IsReversed = Random.Shared.Next(100) < 35, // 35% prob. de salir invertida
                    Position = positions[index]
                })
                .ToList();

            return Json(selected);
        }
    }
}