<img src="Documentation~/banner.png" width="900" alt="ConfigProvider">

[![release](https://img.shields.io/github/v/release/SST-Systems/ConfigProvider)](../../releases)
[![release date](https://img.shields.io/github/release-date/SST-Systems/ConfigProvider)](../../releases)
[![last commit](https://img.shields.io/github/last-commit/SST-Systems/ConfigProvider)](../../commits)
[![license](https://img.shields.io/github/license/SST-Systems/ConfigProvider)](LICENSE.md)

[English](README.md) | **Русский**

---

Доступ к любому ScriptableObject-конфигу по типу.

Централизованный типобезопасный доступ к `ScriptableObject`-конфигам. Описывай конфиги как наследники `Config`, собирай их в один ассет `ConfigCollection` (автосбор в редакторе), клади его в папку `Resources`, вызови `Initialize()` один раз, когда будешь готов — и `ConfigProvider` вернёт любой конфиг через `Get<T>()`.

## Содержание

<details>
<summary>Развернуть</summary>

- [Установка](#установка)
- [Классы](#классы)
- [Использование](#использование)
- [Примечания](#примечания)

</details>

---

## Установка

1. **.unitypackage** — [Releases](../../releases)
2. **UPM** — `Window → Package Manager` → `+` → `Add package from git URL`:
   `https://github.com/SST-Systems/ConfigProvider.git`
   Добавь `#тег` в конец URL для фиксации версии.
3. **Вручную** — склонируй или скачай, скопируй в `Assets/`.

Unity 2021.3+

Самодостаточен — никаких зависимостей, кроме Unity.

---

## Классы

| Тип | Назначение |
|---|---|
| `Config` | Абстрактная база `ScriptableObject` для всех конфигов. |
| `ConfigCollection` | `ScriptableObject` со списком конфигов. В редакторе умеет **автособирать** все ассеты `Config` (галочка + кнопка `Find Force`). |
| `IConfigProvider` | `void Initialize()` + `T Get<T>() where T : Config`. |
| `ConfigProvider` | Загружает коллекцию при вызове `Initialize()`, затем выдаёт конфиги по типу. |

---

## Использование

```csharp
// 1. Опиши конфиги
[CreateAssetMenu(menuName = "Config/PlayerConfig")]
public class PlayerConfig : Config
{
    public int StartingHealth = 100;
}

// 2. Создай ассет ConfigCollection:
//    Create → Config → ConfigCollection, положи его в папку Resources
//    с именем "ConfigCollection". Включи "Auto Collect" (или нажми "Find Force"),
//    чтобы собрать все ассеты Config в проекте.

// 3. Создай провайдер и сам инициализируй его, когда будешь готов:
public class Game
{
    private readonly IConfigProvider _configProvider = new ConfigProvider();

    public void Boot()
    {
        _configProvider.Initialize();          // загрузит ConfigCollection из Resources

        int hp = _configProvider.Get<PlayerConfig>().StartingHealth;
    }
}
```

---

## Примечания

- Вызови `Initialize()` один раз до первого `Get<T>()` — провайдер самодостаточен, поэтому ты сам решаешь, когда его запускать (шаг bootstrap, загрузка сцены, свой конвейер инициализации, …).
- Ассет коллекции должен называться **`ConfigCollection`** и лежать в папке **`Resources`** — он загружается через `Resources.Load<ConfigCollection>("ConfigCollection")`.
- При включённом **Auto Collect** `AssetPostprocessor` обновляет список при любом изменении ассетов; иначе жми **Find Force** в инспекторе.
- `Get<T>()` логирует ошибку и возвращает `null`, если запрошенного конфига нет в коллекции.
- Редакторный инструментарий (автосбор, `Find Force`) обёрнут в `#if UNITY_EDITOR` и вырезается из билдов.

---

## Лицензия

Распространяется под [MIT License](LICENSE.md). Свободно для использования в личных и коммерческих проектах.

Автор — **Egor Shesterikov**.
