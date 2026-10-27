using System.Collections.Generic;
using UnityEngine;

namespace IsntItReallyFunHuh
{
    internal enum ModLanguage
    {
        Auto,
        English,
        Russian,
    }
}

namespace IsntItReallyFunHuh.Localization
{
/// <summary>Tiny two-language string table. Keys are stable identifiers, never user text.</summary>
internal static class Loc
{
    private static readonly Dictionary<string, string> English = new()
    {
        // Window chrome
        ["window.title"] = "Isn't it really fun, huh?",
        ["window.subtitle"] = "A completely fair and balanced team experience",
        ["window.targets"] = "Targets",
        ["window.target.all_but_me"] = "Everyone but me",
        ["window.target.everyone"] = "Everyone",
        ["window.target.pick"] = "Pick scouts",
        ["window.target.none"] = "No targets selected",
        ["window.target.count"] = "{0} selected",
        ["window.amount"] = "Amount",
        ["window.close_hint"] = "{0} closes the menu",
        ["window.log"] = "Recent mischief",
        ["window.empty"] = "No scouts in the lobby yet.",
        ["window.you"] = " (you)",
        ["window.dead"] = " (down)",

        // Tabs
        ["tab.status"] = "Statuses",
        ["tab.prank"] = "Pranks",
        ["tab.item"] = "Items",
        ["tab.director"] = "Director",

        // Status pranks
        ["prank.poison"] = "Poison",
        ["prank.poison.hint"] = "A classic. Slowly drains the fun meter.",
        ["prank.cold"] = "Freeze",
        ["prank.cold.hint"] = "Winter is coming, and it is personal.",
        ["prank.hot"] = "Heat",
        ["prank.hot.hint"] = "A little too cozy.",
        ["prank.drowsy"] = "Drowsy",
        ["prank.drowsy.hint"] = "Nap time, whether they like it or not.",
        ["prank.injury"] = "Injury",
        ["prank.injury.hint"] = "Ouch. Purely educational.",
        ["prank.hunger"] = "Hunger",
        ["prank.hunger.hint"] = "The mountain is a strict dietitian.",
        ["prank.spores"] = "Spores",
        ["prank.spores.hint"] = "Breathe in the local culture.",
        ["prank.curse"] = "Curse",
        ["prank.curse.hint"] = "The nasty one. Heals slower, hurts more.",
        ["prank.chaos"] = "Random chaos",
        ["prank.chaos.hint"] = "Everything at once. The house always wins.",
        ["prank.mercy"] = "Mercy",
        ["prank.mercy.hint"] = "Wakes them up. Hosts also wipe the whole status bar.",

        // Body pranks
        ["prank.ragdoll"] = "Have a rest",
        ["prank.ragdoll.hint"] = "Sends them to sleep. Someone will have to carry them.",
        ["prank.warp_to_me"] = "Come here",
        ["prank.warp_to_me.hint"] = "Teleports the scout right next to you.",
        ["prank.warp_random"] = "Surprise relocation",
        ["prank.warp_random.hint"] = "Teleports the scout next to another scout.",
        ["prank.drop"] = "Drop it",
        ["prank.drop.hint"] = "Forces the held item out of their hands.",

        // Item pranks
        ["prank.gift"] = "Random gift",
        ["prank.gift.hint"] = "Asks the host to put a random item into their hands.",
        ["prank.gift_balloon"] = "Balloon",
        ["prank.gift_balloon.hint"] = "Up, up and away.",
        ["prank.gift_food"] = "Snack",
        ["prank.gift_food.hint"] = "A perfectly normal, possibly cursed meal.",
        ["prank.gift_jetpack"] = "Jetpack",
        ["prank.gift_jetpack.hint"] = "Upgrade their commute. No instructions included.",
        ["prank.gift_bomb"] = "Explosive gift",
        ["prank.gift_bomb.hint"] = "Drops something that goes boom at their feet.",
        ["prank.wake"] = "Wake up",
        ["prank.wake.hint"] = "Get them back on their feet. Charity is rare here.",
        ["prank.trip"] = "Trip",
        ["prank.trip.hint"] = "A sudden meeting with the ground.",
        ["prank.launch"] = "To the sky",
        ["prank.launch.hint"] = "A firm, upward suggestion.",
        ["prank.warp_sky"] = "Stratosphere",
        ["prank.warp_sky.hint"] = "Teleports them high above and lets gravity decide.",
        ["prank.glue"] = "Glue",
        ["prank.glue.hint"] = "Pins their torso in place for a few seconds. Long enough.",
        ["prank.unstick"] = "Unstick",
        ["prank.unstick.hint"] = "Releases a glued scout.",
        ["prank.scoutmaster"] = "Scoutmaster, to them",
        ["prank.scoutmaster.hint"] = "Convinces the Scoutmaster that this scout is the main character.",
        ["prank.scoutmaster_off"] = "Scoutmaster, stand down",
        ["prank.scoutmaster_off.hint"] = "Clears the Scoutmaster's current target.",
        ["prank.kill"] = "Kill",
        ["prank.kill.hint"] = "Instant skeleton. Very permanent. Requires confirmation.",
        ["prank.petrify"] = "Petrify",
        ["prank.petrify.hint"] = "Turns the scout to stone on the spot.",
        ["prank.zombify"] = "Zombify",
        ["prank.zombify.hint"] = "Starts the mushroom zombie transformation (host only).",

        // Director
        ["director.enabled"] = "Fun Director is watching",
        ["director.disabled"] = "Fun Director is asleep",
        ["director.interval"] = "Average interval: {0:0} s",
        ["director.targets_me"] = "Include me",
        ["director.nasty"] = "Allow nasty pranks",
        ["director.hint"] = "While enabled, a random prank hits a random scout every {0:0} seconds on average.",
        ["director.next"] = "Next prank in {0:0} s",
        ["director.now"] = "Prank someone right now",

        // Captions
        ["caption.0"] = "Isn't it really fun, huh?",
        ["caption.1"] = "See? Everyone is having fun.",
        ["caption.2"] = "Team building exercise.",
        ["caption.3"] = "The mountain provides.",
        ["caption.4"] = "Don't worry, it builds character.",
        ["caption.5"] = "This is what friendship looks like.",
        ["caption.6"] = "Fun is mandatory.",
        ["caption.7"] = "You signed up for this.",
        ["caption.8"] = "Look at them go.",
        ["caption.9"] = "Nobody is laughing. That means it's working.",
        ["caption.10"] = "A small price for a great story.",
        ["caption.11"] = "Objectively hilarious.",

        // Misc
        ["log.applied"] = "{0} × {1}",
        ["window.on"] = "Enabled",
        ["window.off"] = "Disabled",
        ["window.confirm"] = "Confirm?",
        ["window.host_only"] = "Only the lobby host can use this one.",
        ["window.failed"] = "Nothing happened. Check the BepInEx log.",
        ["window.hint_nasty"] = "Red pranks ask for a second click. That is the only safety net.",
        ["window.random"] = "Random prank",
        ["window.unstick_all"] = "Unstick everyone",
        ["window.unstuck"] = "Released {0} scouts.",
        ["window.amount_hint"] = "Hover a prank to see what it does.",
    };

    private static readonly Dictionary<string, string> Russian = new()
    {
        ["window.title"] = "Isn't it really fun, huh?",
        ["window.subtitle"] = "Полностью честный и сбалансированный командный опыт",
        ["window.targets"] = "Цели",
        ["window.target.all_but_me"] = "Все, кроме меня",
        ["window.target.everyone"] = "Все",
        ["window.target.pick"] = "Выбрать скаутов",
        ["window.target.none"] = "Никто не выбран",
        ["window.target.count"] = "Выбрано: {0}",
        ["window.amount"] = "Сила",
        ["window.close_hint"] = "{0} закрывает меню",
        ["window.log"] = "Последние шалости",
        ["window.empty"] = "В лобби пока нет скаутов.",
        ["window.you"] = " (вы)",
        ["window.dead"] = " (без сознания)",

        ["tab.status"] = "Статусы",
        ["tab.prank"] = "Шалости",
        ["tab.item"] = "Предметы",
        ["tab.director"] = "Режиссёр",

        ["prank.poison"] = "Яд",
        ["prank.poison.hint"] = "Классика. Медленно портит настроение.",
        ["prank.cold"] = "Заморозка",
        ["prank.cold.hint"] = "Зима близко, и она пришла по их душу.",
        ["prank.hot"] = "Жара",
        ["prank.hot.hint"] = "Слишком уютно. Исправляем.",
        ["prank.drowsy"] = "Сонливость",
        ["prank.drowsy.hint"] = "Тихий час, хочет он того или нет.",
        ["prank.injury"] = "Травма",
        ["prank.injury.hint"] = "Больно. Исключительно в образовательных целях.",
        ["prank.hunger"] = "Голод",
        ["prank.hunger.hint"] = "Гора — строгий диетолог.",
        ["prank.spores"] = "Споры",
        ["prank.spores.hint"] = "Вдохните местную культуру.",
        ["prank.curse"] = "Проклятие",
        ["prank.curse.hint"] = "Та самая гадость: лечится хуже, болит сильнее.",
        ["prank.chaos"] = "Полный хаос",
        ["prank.chaos.hint"] = "Всё сразу. Казино всегда в плюсе.",
        ["prank.mercy"] = "Пощада",
        ["prank.mercy.hint"] = "Поднимает на ноги. Хост ещё и обнуляет всю шкалу статусов.",

        ["prank.ragdoll"] = "Отдохни",
        ["prank.ragdoll.hint"] = "Отправляет в глубокий сон. Кому-то придётся тащить.",
        ["prank.warp_to_me"] = "Ко мне",
        ["prank.warp_to_me.hint"] = "Телепортирует скаута прямо к тебе.",
        ["prank.warp_random"] = "Сюрприз-переезд",
        ["prank.warp_random.hint"] = "Телепортирует скаута к другому скауту.",
        ["prank.drop"] = "Вырони",
        ["prank.drop.hint"] = "Выбивает предмет из рук.",

        ["prank.gift"] = "Случайный подарок",
        ["prank.gift.hint"] = "Просит хоста выдать им случайный предмет прямо в руки.",
        ["prank.gift_balloon"] = "Шарик",
        ["prank.gift_balloon.hint"] = "Вверх, вверх и прочь.",
        ["prank.gift_food"] = "Перекус",
        ["prank.gift_food.hint"] = "Абсолютно обычная, возможно проклятая еда.",
        ["prank.gift_jetpack"] = "Джетпак",
        ["prank.gift_jetpack.hint"] = "Улучшает их способ передвижения. Инструкция не прилагается.",
        ["prank.gift_bomb"] = "Взрывной подарок",
        ["prank.gift_bomb.hint"] = "Роняет что-то взрывающееся прямо им под ноги.",
        ["prank.wake"] = "Проснись",
        ["prank.wake.hint"] = "Поднять скаута на ноги. Милосердие здесь редкость.",
        ["prank.trip"] = "Споткнуться",
        ["prank.trip.hint"] = "Внезапная встреча с землёй.",
        ["prank.launch"] = "В небо",
        ["prank.launch.hint"] = "Настойчивое предложение двигаться вверх.",
        ["prank.warp_sky"] = "В стратосферу",
        ["prank.warp_sky.hint"] = "Телепорт высоко над горой. Дальше решает гравитация.",
        ["prank.glue"] = "Приклеить",
        ["prank.glue.hint"] = "Прибивает торс на несколько секунд. Этого хватит.",
        ["prank.unstick"] = "Отклеить",
        ["prank.unstick.hint"] = "Освобождает приклеенного скаута.",
        ["prank.scoutmaster"] = "Скаутмастер, за ним",
        ["prank.scoutmaster.hint"] = "Убеждает Скаутмастера, что этот скаут — главный герой.",
        ["prank.scoutmaster_off"] = "Скаутмастер, отбой",
        ["prank.scoutmaster_off.hint"] = "Сбрасывает текущую цель Скаутмастера.",
        ["prank.kill"] = "Убить",
        ["prank.kill.hint"] = "Мгновенный скелет. Очень необратимо. Нужно подтверждение.",
        ["prank.petrify"] = "Окаменить",
        ["prank.petrify.hint"] = "Превращает скаута в камень на месте.",
        ["prank.zombify"] = "Зомбировать",
        ["prank.zombify.hint"] = "Запускает превращение в грибного зомби (только хост).",

        ["director.enabled"] = "Режиссёр смотрит",
        ["director.disabled"] = "Режиссёр спит",
        ["director.interval"] = "Средний интервал: {0:0} с",
        ["director.targets_me"] = "Включая меня",
        ["director.nasty"] = "Разрешить злые шалости",
        ["director.hint"] = "Пока включено, случайная шалость настигает случайного скаута в среднем раз в {0:0} секунд.",
        ["director.next"] = "Следующая шалость через {0:0} с",
        ["director.now"] = "Подшутить прямо сейчас",

        ["caption.0"] = "Isn't it really fun, huh?",
        ["caption.1"] = "Видите? Всем весело.",
        ["caption.2"] = "Упражнение на командную работу.",
        ["caption.3"] = "Гора даёт.",
        ["caption.4"] = "Не переживайте, это закаляет характер.",
        ["caption.5"] = "Вот так выглядит дружба.",
        ["caption.6"] = "Веселье обязательно.",
        ["caption.7"] = "Вы сами подписались.",
        ["caption.8"] = "Смотрите, как они бегут.",
        ["caption.9"] = "Никто не смеётся. Значит, работает.",
        ["caption.10"] = "Малая цена за отличную историю.",
        ["caption.11"] = "Объективно смешно.",

        ["log.applied"] = "{0} × {1}",
        ["window.on"] = "Включён",
        ["window.off"] = "Выключен",
        ["window.confirm"] = "Точно?",
        ["window.host_only"] = "Это доступно только хосту лобби.",
        ["window.failed"] = "Ничего не произошло. Проверьте лог BepInEx.",
        ["window.hint_nasty"] = "Красные шалости просят второй клик. Это единственная страховка.",
        ["window.random"] = "Случайная шалость",
        ["window.unstick_all"] = "Отклеить всех",
        ["window.unstuck"] = "Освобождено скаутов: {0}",
        ["window.amount_hint"] = "Наведите на шалость, чтобы узнать, что она делает.",
    };

    private static Dictionary<string, string> _active = English;

    public static void Configure(ModLanguage language)
    {
        ModLanguage resolved = language;
        if (resolved == ModLanguage.Auto)
        {
            resolved = Application.systemLanguage == SystemLanguage.Russian
                ? ModLanguage.Russian
                : ModLanguage.English;
        }

        _active = resolved == ModLanguage.Russian ? Russian : English;
    }

    public static string Get(string key)
    {
        return _active.TryGetValue(key, out string? value) ? value : key;
    }

    public static string Format(string key, params object[] args)
    {
        return string.Format(Get(key), args);
    }

    public static bool IsRussian => ReferenceEquals(_active, Russian);
}

}
