# MCPSoftMaker: guía de instalación

[English](../Installation.md) | [Français](../fr/Installation.md) | [Deutsch](../de/Installation.md) | [Italiano](../it/Installation.md) | **Español** | [Português](../pt/Installation.md) | [中文](../zh/Installation.md) | [日本語](../ja/Installation.md) | [العربية](../ar/Installation.md) | [Русский](../ru/Installation.md) | [हिन्दी](../hi/Installation.md)

> La interfaz y los documentos en inglés son la referencia: las traducciones las escribió Claude y no las han revisado hablantes nativos.

MCPSoftMaker es un programa con una ventana y un servidor MCP para Claude. Una vez instalado, Claude Code puede crear y modificar sus diseños con sus herramientas. Un solo programa lo instala todo: no hacen falta .NET ni derechos de administrador.

**Versión de demostración.** Estos instaladores contienen la versión de demostración de MCPSoftMaker: todas las funciones, durante 10 minutos. Después hay que esperar 10 minutos para volver a iniciarla. Los 10 minutos siguen contando con la ventana cerrada, y el servidor MCP los comparte. Sus proyectos quedan guardados, y los programas que usted crea no tienen límite de tiempo.

## 1. Descargar el instalador

| Sistema | Instalador |
| --- | --- |
| Windows 10 u 11, 64 bits | [WINDOWS/MCPSoftMakerDemoSetup.exe](../../Installation/WINDOWS/MCPSoftMakerDemoSetup.exe) |
| Linux con un escritorio gráfico, 64 bits (x64) | [LINUX/MCPSoftMakerDemoSetup](../../Installation/LINUX/MCPSoftMakerDemoSetup) |
| macOS, chip de Apple (M1 o posterior) | [MACOS/MCPSoftMakerDemoSetup-AppleSilicon](../../Installation/MACOS/MCPSoftMakerDemoSetup-AppleSilicon) |
| macOS, procesador Intel | [MACOS/MCPSoftMakerDemoSetup-Intel](../../Installation/MACOS/MCPSoftMakerDemoSetup-Intel) |

En la página del archivo, haga clic en **Download raw file**.

Para comprobar el archivo, compare su SHA-256 con el de [SHA256SUMS](../../Installation/SHA256SUMS).

## 2. Iniciar el instalador

### Windows

Haga doble clic en `MCPSoftMakerDemoSetup.exe`. El instalador no está firmado: si Windows muestra un aviso azul, haga clic en **Más información** y después en **Ejecutar de todas formas**.

### Linux

En un terminal, en la carpeta de la descarga:

```
chmod +x MCPSoftMakerDemoSetup
./MCPSoftMakerDemoSetup
```

Si la ventana no se abre en Debian o Ubuntu, instale sus bibliotecas:

```
sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev
```

### macOS

En un terminal, en la carpeta de la descarga. La segunda orden es necesaria porque Apple no ha comprobado el instalador. En un Mac con Intel, sustituya `AppleSilicon` por `Intel`.

```
chmod +x MCPSoftMakerDemoSetup-AppleSilicon
xattr -d com.apple.quarantine MCPSoftMakerDemoSetup-AppleSilicon
./MCPSoftMakerDemoSetup-AppleSilicon
```

## 3. Seguir los pasos

1. Elija su idioma arriba a la derecha.
2. Haga clic en **Instalar**.
3. Lea el aviso legal, acéptelo y haga clic en **Siguiente**.
4. Deje marcado **Claude Code** para añadir el servidor MCP. También puede añadir **Claude Desktop**, **Visual Studio Code** y **Visual Studio**.
5. Desmarque los programas que no tenga: sin Claude Code, por ejemplo, el instalador indica un error al final, pero MCPSoftMaker queda instalado.
6. Haga clic en **Instalar** abajo y después en **Cerrar**.

## 4. Usarlo desde Claude

1. Reinicie Claude Code, o el otro programa que haya elegido.
2. En un terminal, `claude mcp list` debe mostrar `softmaker`.
3. Pida a Claude: «abre MCPSoftMaker».

Para añadir más tarde el servidor MCP a Claude Code, sin el instalador:

```
# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp
```

## 5. Actualizar, reparar o desinstalar

Para actualizar, cierre MCPSoftMaker y las sesiones de Claude Code que lo usan, descargue el nuevo instalador y haga clic en **Reparar**. El mismo botón repara una instalación dañada.

Para quitar MCPSoftMaker, inicie el instalador y haga clic en **Desinstalar**. También quita el servidor MCP de Claude y de los editores.

Sus proyectos y su lista se conservan en todos los casos.

El instalador de Windows se ha abierto y se ha comprobado su contenido. Los instaladores de Linux y macOS aún no se han probado en un ordenador real.
