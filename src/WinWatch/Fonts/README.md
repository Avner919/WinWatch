# Fonts

Шрифты, которые приложение несёт с собой, чтобы виджет выглядел одинаково на машинах,
где эти шрифты не установлены в систему.

Ожидаемое содержимое:

| Файл | Что это |
|------|---------|
| `Comforter-Regular.ttf` | **Comforter** (Google Fonts) — рукописный шрифт цифр циферблата, лицензия SIL Open Font License 1.1 |
| `OFL.txt` | текст лицензии OFL, обязателен при распространении шрифта |

Подключение: файлы добавляются как WPF-ресурсы в `WinWatch.csproj` и используются через
`pack://application:,,,/Fonts/#Comforter` — установка в систему не требуется.

Скачать Comforter: https://fonts.google.com/specimen/Comforter (кнопка «Download family»).
