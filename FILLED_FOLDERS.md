# FILLED_FOLDERS.md — каталог заполненных папок

Большинство папок в репозитории — пустые заглушки (одинаковый хеш пустого дерева
`d564d0bc3dd917926892c55e3706cc116d5b165e`, внутри только `.gitkeep`). Ниже — таблица
папок с реальными файлами; количество считает файлы без `.gitkeep`.

Обновлено 2026-12-12: Login проверен по исходникам; для остальных модулей сохранены
прежние пометки о полноте разбора.

## Заполненные папки

| Папка | Файлов | Ключевые файлы | Статус разбора |
|---|---|---|---|
| `LVMain.exe` | 151 | `LVMain/Security.cs`, `LVMain/CLicense.cs`, `LVMain/LogUsers.cs`, `LVMain/frmPassword.cs`, `LVMain/frmLicense.cs` | Разобрано: лицензирование (`Security`, `CLicense`), почта лицензии (`LogUsers`, не про пароль пользователя) |
| `Mantis.LVision.Interfaces.dll` | 217 | `ProductKey.cs`, `CryptoX.cs` | Разобрано полностью: шифрование лицензионного ключа (устаревший CryptoAPI/RC2-подобный путь + новый путь на AES с маркером `414E5F...`) |
| `Mantis.LVision.Proxy.dll` | 58 | `WsUsers.cs` | Разобрано: это только тонкий клиент-прокси (`modDebug.ExecuteDebug` → серверная сборка `Mantis.LVision.DBAccess.Users.dll`), собственной реализации проверки пароля нет |
| `Mantis.LVision.DBAccess.Users.dll` | 13 | **`CCrypto.cs`**, `SecurityServer.cs`, `Security.cs`, `LicDetails.cs` | **`CCrypto.cs` разобран и ПОДТВЕРЖДЁН** — это алгоритм шифрования `LV_Users.usr_Password` (AES-256-CBC, фиксированные ключ/IV в коде, свой Base64 с багом). `SecurityServer.cs` в этой сборке — про лицензию, ещё не читали (возможен дубликат логики из `LVMain/SecurityServer.cs`, не проверено) |
| `Mantis.LVision.Users.dll` | 47 | `CUserInfo.cs`, `CUserTools.cs` | `CUserInfo.cs` — просто DTO. `CUserTools.cs` — вспомогательные функции интерфейса (деревья, гриды), **не содержит вход/проверку пароля**. Не рецензировано: `frmManageUsers.cs`, `frmChangePassword_Design.cs`, `UsersComponent.cs` — вероятные кандидаты на логику смены/проверки пароля при следующем шаге |
| `Mantis.LVision.Common.dll` | 100 | — | Декомпилировано, содержимое НЕ рецензировано в чате |
| `Mantis.LVision.Login.dll` | 16 | `Mantis.LVision.Login/frmLogin.cs`, `frmNewLogin.cs`, `frmChangePassword.cs`, `frmChangePassword_Design.cs`, `LoginTextBox.cs` | UI входа и смены пароля разобран. `frmLogin`/`frmNewLogin` выбирают ЦР и логистическую площадку, получают данные пользователя через `WsUsers`, обрабатывают истёкший пароль и загружают категории; новая форма также учитывает тип входа и настройку доступа к площадкам. `frmChangePassword` проверяет заполнение/совпадение нового пароля и вызывает `WsUsers.ChangeUserPassword`. Это клиентский UI, а не реализация проверки/хранения пароля: `Mantis.LVision.Proxy.dll/WsUsers.cs` маршрутизирует вызовы к `Mantis.LVision.DBAccess.Users.dll`. Серверную реализацию методов авторизации/смены пароля в этой задаче не разбирали; шифрование `CCrypto.cs` задокументировано отдельно выше. Ресурсные и сгенерированные файлы просмотрены лишь на предмет состава, не построчно |

## Не заполненные (пустые) папки

286 остальных папок верхнего уровня содержат только `.gitkeep` и пустой `tree`.
Decompile-ить их стоит по мере необходимости, не все сразу.

## Файлы в корне репозитория

| Файл | Назначение |
|---|---|
| `README.md` | Пусто (только заголовок) |
| `Список_dll_программы.md` | Полный список DLL программы (справочно, не разбирался построчно) |
| `FILLED_FOLDERS.md` | Этот файл |

## Самое ценное для `wms-web` на сегодня

`Mantis.LVision.DBAccess.Users.dll/Mantis.LVision.DBAccess.Users/CCrypto.cs` —
алгоритм пароля, экспериментально подтверждён на двух реальных парах
(пароль → `LV_Users.usr_Password`). Описание алгоритма (без самих байт ключа/IV)
вынесено в публичный репозиторий `wms-web`, `docs/modules/00-auth.md`.
