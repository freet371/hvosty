**Idiomas:** [Русский](README.md) · [English](README.en.md) · **Español** · [Português (BR)](README.pt-BR.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Italiano](README.it.md) · [Türkçe](README.tr.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md)

# Hvosty

Aplicación en segundo plano para Windows que recuerda lo que dejaste a medias: archivos que descargaste y nunca abriste. Vigila en silencio la carpeta de descargas y una vez al día (a las 18:00 por defecto) muestra una lista para revisar. Para cada archivo:

- **Abrir** — ejecutar el archivo y quitarlo de la lista;
- **Papelera** — enviarlo a la papelera de reciclaje (reversible, sin confirmaciones);
- **Mañana** — posponer hasta la próxima revisión;
- **No es pendiente** — no volver a recordar este archivo.

Principio: mejor omitir un pendiente real que mostrar uno falso.
Todos los datos se quedan en este ordenador (`%LOCALAPPDATA%\Hvosty`); no se envía nada.
La interfaz está disponible en 10 idiomas y sigue automáticamente el idioma de Windows.

## Cómo se detecta un pendiente

- el archivo se descargó hace más de 24 horas y su tamaño no ha cambiado desde entonces;
- después de descargarlo nunca se abrió ni se modificó (NTFS LastAccess);
- no es pendiente: descargas incompletas (`.crdownload`, `.part`, `Unconfirmed *`),
  archivos vacíos, accesos directos, archivos ocultos y del sistema, marcadores de posición de OneDrive;
- si el volumen no actualiza la fecha de acceso, la aplicación no adivina y no muestra nada.

## Compilación

Se necesita el SDK de .NET 10.

```
dotnet test
dotnet publish src/Hvosty/Hvosty.csproj -c Release -o publish
```

Binario listo: `publish/Hvosty.exe` (un solo archivo, sin instalación) — o descárgalo
de la [página de releases](https://github.com/freet371/hvosty/releases) (v0.2.0 o posterior).

## Ejecución

```
Hvosty.exe                    — funciona en segundo plano, icono en la bandeja
Hvosty.exe --review           — mostrar la revisión de inmediato
Hvosty.exe --settings <ruta>  — usar otro archivo de configuración
```

Configuración: `%LOCALAPPDATA%\Hvosty\settings.json` (hora de la revisión, umbrales de antigüedad).
El inicio automático se activa con una casilla en el menú del icono de la bandeja.
Idioma de la interfaz: `"Language": "auto"` por defecto (sigue el idioma de Windows);
se puede fijar: ru, en, es, pt-BR, fr, de, it, tr, zh-CN, ja.
El idioma se puede cambiar directamente en el menú del icono de la bandeja → **Idioma** (cambio inmediato, sin reinicio).

## Prueba E2E en una carpeta de prueba

```
powershell -ExecutionPolicy Bypass -File scripts/test-e2e.ps1
```

El script imprime el comando listo con `--settings`, un directorio de estado aislado
(`%LOCALAPPDATA%\Hvosty-test`) y la lista esperada de pendientes.
