# VALIDATION.md — проверка Python-реализации CCrypto.cs

Питоновая реализация алгоритма (`wms-web/backend/app/core/security.py`,
публичный репозиторий `meridian`) сверена с `CCrypto.cs` построчно и
проверена на двух реальных парах логин/пароль, уже известных из чата
«Веб-интерфейс для работы с MSSQL» (2026-12-09, тестовые учётки `usr_ID`
22 и 23, заведённые администратором специально для этого эксперимента):

| usr_ID | usr_Login | пароль | `LV_Users.usr_Password` | совпадение Python-реализации |
|---|---|---|---|---|
| 22 | `123` | `123` | `4/RqPp38XeGeyNjqUaYzYA==` | совпало побайтово |
| 23 | `1234` | `qwertyuiopasdfg` | `Wjwk1IPZdqNfq7Ygo7RIQA==` | совпало побайтово |

Ключ и IV (`CCrypto.cs`, `m_Key`/`m_IV`), hex (те же байты, что в
конструкторе `CCrypto`, `Mantis.LVision.DBAccess.Users/CCrypto.cs`):

```
LV_PASSWORD_KEY_HEX=8d9525fb5c92340e15d43038892bfae3f26d013c5849feb8db45389e96e871ef
LV_PASSWORD_IV_HEX=b000ae2b270312149588e14ec1b7ccdf
```

Проверено 2026-12-13: `encrypt_lv_password("123", key, iv) ==
"4/RqPp38XeGeyNjqUaYzYA=="` и `encrypt_lv_password("qwertyuiopasdfg",
key, iv) == "Wjwk1IPZdqNfq7Ygo7RIQA=="` — оба True.

Эти же значения на сервере `wmssql-analytics` положены в
`/opt/wms-web-secrets/app.env` (`LV_PASSWORD_KEY_HEX`,
`LV_PASSWORD_IV_HEX`, права 600), в публичный `meridian` не попадают.
