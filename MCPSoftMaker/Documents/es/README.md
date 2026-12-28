# MCPSoftMaker

[English](../../README.md) | [Français](../fr/README.md) | [Deutsch](../de/README.md) | [Italiano](../it/README.md) | **Español** | [Português](../pt/README.md) | [中文](../zh/README.md) | [日本語](../ja/README.md) | [العربية](../ar/README.md) | [Русский](../ru/README.md) | [हिन्दी](../hi/README.md)

> La interfaz y los documentos en inglés son la referencia: las traducciones las escribió Claude y no las han revisado hablantes nativos.

MCPSoftMaker es un programa gráfico y un servidor MCP para Claude Code. Usted dibuja un programa con una pantalla visual, y Claude Code escribe su código fuente en un proyecto real en su disco. Funciona en Windows, Linux y macOS.

![Una tienda dibujada en MCPSoftMaker: el diseño, la paleta y las propiedades](design.png)

| Documento | Contenido |
| --- | --- |
| [Guía de instalación](Installation.md) ([PDF](Installation.pdf)) | Cómo descargar e instalar el programa, y conectarlo a Claude |
| [Guía de usuario](UserGuide.md) ([PDF](UserGuide.pdf)) | Cómo instalar y usar el programa, paso a paso |
| [Guía de referencia](Guide.md) ([PDF](Guide.pdf)) | Cada página, opción, formato y límite |
| [Ejemplos](../../Examples/README.md) | 77 proyectos para importar (en inglés) |
| [Todos los idiomas](../README.md) | Los documentos en once idiomas |

**Versión de demostración.** Estos instaladores contienen la versión de demostración de MCPSoftMaker: todas las funciones, durante 10 minutos. Después hay que esperar 10 minutos para volver a iniciarla. Los 10 minutos siguen contando con la ventana cerrada, y el servidor MCP los comparte. Sus proyectos quedan guardados, y los programas que usted crea no tienen límite de tiempo.

## Crear un programa en minutos, con o sin Claude Code

Escriba lo que gestiona el programa, vea sus pantallas mientras escribe, pruébelas y haga clic en RUN. MCPSoftMaker escribe por sí mismo el código fuente para los frameworks de C# y para Python (Tkinter, Flask, Bottle, FastAPI); Claude Code, o usted, pueden escribir el resto o ir más lejos.

- **QUICK CREATION**: una línea para cada cosa que se gestiona, como `Customers: Name, Email`. Las tablas, sus enlaces, las pantallas o las rutas, y las funciones se crean al instante.
- **Vista previa**: VIEW SCREEN, VIEW PAGE o VIEW PROCESS, abajo a la derecha, ejecuta el diseño con filas de ejemplo antes de que exista el código.
- **WRITE THE PROGRAM**: el diseño se convierte en código C# o Python real, sin ninguna IA. Su propio código nunca se modifica.
- **Otro lenguaje**: en RUN, el mismo diseño también se inicia en los demás lenguajes de su tipo de programa, como Python para una ventana C#.
- **PACKAGE**: crea instaladores para Windows, Linux y macOS, firmados si quiere, con las mismas páginas que el de MCPSoftMaker.
- **Primera pantalla**: elija la pantalla que se abre primero, también con RUN. VIEW redibuja el árbol del proyecto a partir de ella.
- **DEFINITION**: un doble clic o un clic derecho sobre un objeto muestra qué es, sus enlaces, todas sus propiedades y sus acciones.
- **Varias bases de datos**: enlaces entre sus tablas, índices para una lectura más rápida, y un visor, VIEWER, que las dibuja todas.
- **Pantallas listas**: 127 conjuntos en doce campos, entre ellos finanzas, sistema, red, OS y comunicación. El puntero muestra una imagen de cada uno. Cada uno de los doce campos tiene al menos diez conjuntos.
- **Ciencias y mensajes**: plugs, pasos y pantallas listas para matemáticas, física, biología y comunicación, con fórmulas que calculan de verdad.
- **Cuatro temas**: claro, oscuro, azul claro y azul oscuro, con el pequeño dibujo de arriba a la derecha.
- **Dispositivos y mapas**: lea un sensor o controle una placa por USB, puerto serie o MQTT, con un dispositivo simulado para empezar; muestre puntos GPS en un mapa y mida distancias.
- **DELETE**: elimina un proyecto, su carpeta y su repositorio de GitHub, después de una confirmación.

![VIEW SCREEN](../images/preview.png)

![VIEW SCREEN](../images/devices-preview.png)

*El ejemplo SensorStation en la vista previa, con un dispositivo simulado. Mapa: © OpenStreetMap contributors.*

## Un recorrido en imágenes

**1. Empieza con un ejemplo o con un proyecto nuevo.** 30 ejemplos son programas completos con sus pruebas y 47 son diseños para modificar y mandar a escribir.

![La página EXAMPLES](../images/examples.png)

**2. Dibuje las pantallas y diga qué ocurre.** Una función es una cadena de pasos; una condición tiene dos caminos.

![La página FUNCTIONS](../images/functions.png)

**3. Pida a Claude Code que escriba el programa.** Lee el diseño, escribe el código, lo compila y lo prueba.

![La página CODE AGENT](../images/claude-code.png)

**4. Ejecútelo, pruébelo y finalícelo.** En cualquier momento, desde el primer minuto del proyecto.

![La página RUN](../images/run.png)

**5. Darlo a otras personas.** PACKAGE crea los instaladores, con una firma si la quiere.

![PACKAGE](../images/package.png)

**6. Use los programas terminados.** Un clic los inicia, y los programas web muestran su salida.

![La página APPLICATIONS](../images/applications.png)

**7. Gestione todos los proyectos.** Duplique, cambie el nombre, exporte a un solo archivo, importe y quite.

![La página PROJECTS](../images/projects.png)

## Funcionalidades

- **Nuevo proyecto**: aplicación de escritorio, servidor web, API web o aplicación móvil en C#, Python, TypeScript, JavaScript, Java, Rust o C++. Cada framework muestra su licencia y los componentes de pago están marcados. Las pruebas, GitHub Actions, Dockerfile, la licencia y el README son opcionales o están incluidos.
- **Importar un programa**: incorpora un programa escrito fuera de MCPSoftMaker. Reconoce el lenguaje y el framework, comprueba que MCPSoftMaker puede compilarlo, muestra una ventana de validación y, tras tu confirmación, lo copia en un proyecto nuevo, inicia un repositorio Git y puede enviarlo a GitHub. Las salidas de compilación, las cachés y los archivos que pueden contener secretos quedan excluidos. Sus pantallas, enlaces, funciones, datos y modelos se leen de su código y se dibujan en MCPSoftMaker.
- **Con o sin Claude Code**: el diseño, la generación del andamiaje, la edición en tu propio editor, la ejecución, la exportación y la importación funcionan todas sin Claude Code. Solo es necesario para que MCPSoftMaker te escriba un programa desde la página CODE AGENT.
- **Primero en local**: el proyecto está en una carpeta local con un repositorio Git. Se puede conectar y sincronizar un repositorio de GitHub existente.
- **Editor**: encuentra Visual Studio Code, Cursor, Visual Studio y Rider, e instala las extensiones del lenguaje en Visual Studio Code y Cursor.
- **Espacios de trabajo**: uno por proyecto, en grupos. Un árbol muestra todo el proyecto. Un espacio de trabajo se puede bloquear.
- **EASY, SIMPLE y EXPERT**: tres botones arriba a la derecha eligen la vista. EASY es para quien nunca ha hecho un programa: cada página se explica sola, y **EASY ASSISTANCE** crea con usted, una pregunta cada vez, con ejemplos y la ayuda de una IA cuando la hay. SIMPLE, la vista del primer inicio, solo muestra lo que necesita un programa pequeño. EXPERT muestra todas las páginas y opciones.
- **DESIGN**: arrastre plugs (controles o puntos de acceso) a una pantalla, muévalos y cambie su tamaño, y luego arrastre desde un punto naranja hasta otro plug para enlazarlos.
- **LINKS**: mapa de las ventanas, ventanas hijas MDI, espacios de trabajo, diálogos, páginas o recursos, y de los enlaces entre ellos.
- **FUNCTIONS**: pasos enlazados entre sí y con los objetos del proyecto.
- **Propiedades y acciones**: pantallas, plugs, enlaces, funciones, pasos y datos tienen sus propias propiedades, que se ajustan antes de que Claude Code escriba el código. El menú ACTIONS hace enseguida los trabajos habituales: duplicar, alinear, invertir un enlace, insertar un paso, ordenar.
- **DATA**: SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV o XML, con tablas. SQLite y el almacenamiento en archivos se pueden crear en la carpeta del proyecto. Un editor construye las tablas, muestra y cambia las filas del archivo, y ejecuta comandos SQL.
- **MODELS**: un asistente (Scenario, Data, Train, Evaluate, Use) que entrena un modelo pequeño en su ordenador: generación de texto, clasificación de textos, preguntas y respuestas, predicción de un número o grupos de textos. También usa los modelos de Ollama y 24 micromodelos de Microsoft y otras empresas, vuelve a entrenar un modelo y combina varios modelos en uno solo.
- **AGENTS**: agentes de IA simples o recursivos para su programa, con Claude u Ollama.
- **CLAUDE TOOLS**: skills, subagentes, hooks y servidores MCP para Claude Code.
- **CODE AGENT**: una petición que envía el diseño y su texto a Claude Code.
- **Elección del agente**: en cualquier momento, la lista de la izquierda elige quién escribe el código: Claude Code, Codex (ChatGPT), Mistral Vibe, GitHub Copilot, Gemini CLI, Cursor y otros 16, su propio comando, o una página web como ChatGPT o Le Chat.
- **COLORS** (COLORES): temas ya preparados, o sus propios colores para el fondo, los textos y los botones, para un plug, una pantalla o todo el programa, en ventanas y páginas web.
- **RUN**: inicia y prueba el programa en cualquier momento, instala los paquetes de los proyectos Python y Node.js, y abre un programa web en el navegador. Tras un fallo, un clic prepara la petición para que Claude Code lo corrija.
- **APPLICATIONS**: los programas finalizados, con su versión y sus notas, para iniciar, detener, actualizar o quitar.
- **PROJECTS**: duplique, cambie el nombre, exporte, importe o quite los proyectos de la base de datos. Un proyecto exportado es un solo archivo `.softmaker`, con o sin su código fuente. Los secretos y los archivos ignorados por Git quedan fuera.
- **Once idiomas**: la interfaz empieza en inglés. La lista de arriba a la derecha la cambia a francés, alemán, italiano, español, portugués, chino, japonés, árabe, ruso o hindi, y cada página conserva la misma disposición.
- **EXAMPLES**: 77 proyectos para todos los frameworks, en la carpeta [Examples](../../Examples/README.md).

### Aplicaciones de escritorio

| Lenguaje | Frameworks |
| --- | --- |
| C# | Avalonia, .NET MAUI (Windows and Mac), WPF, Windows Forms |
| Python | Tkinter, PySide6, wxPython |
| TypeScript | Electron |
| Java | Swing, JavaFX |
| Rust | egui, Iced |
| C++ | Qt Widgets (CMake), wxWidgets (CMake) |

Los programas WPF y Windows Forms solo se inician en Windows. Linux y macOS pueden compilarlos de todos modos. Un proyecto .NET MAUI necesita una instalación más, que pide derechos de administrador: `dotnet workload install maui-windows`.

### Sitios web y API web

| Lenguaje | Sitio web | API web |
| --- | --- | --- |
| C# | Blazor Server, Razor Pages, MVC | Minimal API, Controllers, FastEndpoints |
| Python | Django, Flask con Jinja2, FastAPI con Jinja2, Bottle | FastAPI, Litestar |
| TypeScript or JavaScript | React (TSX o JSX), Vue (Vite), Express con EJS | Express, Fastify |
| Java | Spring Boot con Thymeleaf | Spring Boot REST, Javalin |
| Rust | Axum con Askama | Axum |
| C++ | Drogon con páginas CSP (CMake) | Crow (CMake) |

- **Django** incluye su sitio de administración y SQLite. En un servidor real, defina `DJANGO_SECRET_KEY`, `DJANGO_ALLOWED_HOSTS` y, detrás de HTTPS, `DJANGO_TRUSTED_ORIGINS`.
- **React** usa Vite. Las páginas se ejecutan en el navegador: sus datos vienen de una API web. El Dockerfile las sirve con nginx.

### Aplicaciones móviles

| Framework | Lenguaje | Funciona en |
| --- | --- | --- |
| Avalonia | C# | Android, iPhone y ordenador |
| .NET MAUI | C# | Android y iPhone |
| Blazor PWA | C# | El navegador de cualquier teléfono, sin tienda de aplicaciones |
| Kivy | Python | Android y iPhone |
| Expo | TypeScript | Android y iPhone |
| Android | Java | Android |
| Dioxus | Rust | Android, iPhone y ordenador |

El README de cada proyecto da los comandos para un teléfono. Android necesita el SDK de Android y Java; un iPhone necesita un Mac con Xcode.

### Plugs por campo y pantallas ya preparadas

Las paletas de DESIGN y FUNCTIONS tienen plugs y pasos para ciencia, administración, finanzas, vídeo y audio, juegos, correo electrónico y móvil. **ADD READY-MADE SCREENS** dibuja las pantallas, los enlaces y las funciones de todo un campo. Son un diseño: Claude Code escribe después su código.

![DESIGN: Physics](../images/science.png)

![DESIGN: Colores](../images/colors.png)

### Código C# añadido al proyecto

Este código no necesita ni MCPSoftMaker ni Windows. Un programa en otro lenguaje lo llama a través del servidor REST.

| Proyecto | Contenido |
| --- | --- |
| `<Name>.Models` | Los modelos entrenados y los clientes de Ollama, sin ningún paquete |
| `<Name>.Agents` | Los agentes de IA, con sus límites (turnos, niveles, agentes, tokens, minutos) y aprobaciones |
| `<Name>.Api` | Servidor REST para los modelos y los agentes |
| `<Name>.Security` | La biblioteca de seguridad propia: cifrados, TCP y el ML-KEM poscuántico, sin ningún paquete |

Un agente Claude usa la API de Claude, que se factura aparte de Claude Code:

```
ant auth login   # or set ANTHROPIC_API_KEY, ant CLI: https://platform.claude.com/docs/en/cli-sdks-libraries/cli/quickstart
```

Su modelo predeterminado, Claude Opus 5.6, necesita una conservación de datos de 30 días. Si Claude rechaza una petición, puede responder un modelo de reserva.

### Seguridad, cifrado y comunicación

A un proyecto se le puede dar una biblioteca de seguridad propia, **sin paquete externo**, escrita para C# y para Rust. Se copia en el proyecto como `<Name>.Security` (un módulo Rust `security`), y las paletas DESIGN y FUNCTIONS obtienen pasos de seguridad (cifrar, descifrar, calcular una huella, firmar, verificar una firma, intercambiar una clave, derivar una clave de una contraseña, además del servidor TCP, conectar, enviar y recibir).

| Parte | Contenido |
| --- | --- |
| Cifrados | AES-256-GCM y ChaCha20-Poly1305 (autenticados), contraseñas PBKDF2, SHA-2, HMAC; en C# también RSA-OAEP, ECDH y ECDSA |
| Poscuántico | ML-KEM-768 (FIPS 203), escrito desde cero sobre un Keccak propio, con un sobre que lo une a un cifrado rápido. Las versiones C# y Rust coinciden byte a byte |
| Comunicación | Un cliente y un servidor TCP sobre IPv4 e IPv6 a la vez, con un modo seguro opcional: TLS en C#, un canal cifrado con ML-KEM en Rust |

Los cifrados comunes en C# usan la criptografía integrada en la plataforma, que está contrastada; el ML-KEM poscuántico y los hashes son propios, para que un programa no dependa de nada externo. La criptografía propia se ofrece para este producto; audítela antes de un uso de alto riesgo.

Un proyecto C# también puede ser **ofuscado y protegido** al finalizar:

- **Ofuscar** oculta las cadenas de texto en claro del programa. El trabajo se hace sobre una copia, así su propio código fuente nunca se modifica, y los lugares donde una cadena no puede convertirse en una llamada (constantes, atributos, etiquetas `case`, cadenas interpoladas, literales y en bruto) se dejan intactos.
- **Anti-manipulación** construye una versión Release endurecida (sin símbolos, sin soporte de depurador), hace que el programa terminado se niegue a ejecutarse bajo un depurador, y lo sella con su propio hash para que un cambio posterior del archivo se note. Un programa administrado no puede guardar un secreto verdadero: esto detiene por tanto la manipulación ocasional y la depuración ordinaria, no a un ingeniero inverso paciente.

Elija las opciones al crear un proyecto, o añádalas más tarde con la herramienta `add_security`.

### Correo electrónico

La paleta FUNCTIONS tiene un grupo **Email** para que un programa use el correo como cliente, como servidor o ambos: abrir un buzón y enviar con SMTP, recuperar y leer con IMAP o POP3, componer un mensaje con sus adjuntos, ejecutar un servidor que recibe por SMTP en IPv4 e IPv6, y procesar el correo entrante analizándolo y filtrándolo por reglas. Claude Code los escribe con la biblioteca de correo del proyecto, como MailKit para C#; el diseño solo registra la intención y los nombres, nunca una cuenta ni una contraseña.

## Inicio

Descargue el instalador de su sistema de la carpeta [Installation](../../Installation) y siga la [guía de instalación](Installation.md). El código fuente está en un repositorio privado.

## Uso desde Claude Code

Claude puede abrir la interfaz, importar un ejemplo, crear, duplicar y exportar proyectos, añadir pantallas, controles, enlaces, fuentes de datos, funciones, pantallas ya preparadas, modelos, agentes, un servidor REST y herramientas de Claude Code, leer un diseño y procesar las peticiones guardadas con **LEAVE FOR THE AGENT**. La interfaz abierta muestra los cambios en menos de dos segundos.

## Qué puede hacer Claude Code

**GENERATE** ejecuta Claude Code en la carpeta del proyecto, con su cuenta y sus límites de uso. Puede modificar archivos y ejecutar los comandos de compilación, pruebas y paquetes del lenguaje. Los demás comandos se rechazan. Revise el código antes de publicarlo.

## Límites

- GitHub Actions compila, instala y prueba MCPSoftMaker en Windows, Linux (Ubuntu) y macOS. En macOS se ejecutan todas las pruebas salvo la que comprueba que la disposición es la misma en todos los idiomas, que depende de la medición del texto del sistema. En Linux y macOS, nadie ha usado todavía su ventana a mano. Otro sistema Unix, como FreeBSD, necesita una versión de .NET 11 para él, y no se ha probado.
- En Linux y macOS, **STOP** cierra enseguida un programa finalizado que tiene una ventana, sin preguntar si se guarda.
- RUN y FINALIZE se han probado con proyectos C#, Python y Rust. Los comandos para Node.js y Java no se han probado desde RUN. Una aplicación para teléfono no se puede finalizar.
- Los programas que MCPSoftMaker escribe por sí mismo se han construido y probado con los frameworks de C#. La versión móvil solo se ha probado en un ordenador.
- Los programas que Claude Code escribe a partir de los 47 ejemplos de diseño no se han probado.
- Un proyecto importado contiene código que puede haber escrito otra persona: ejecútelo solo si confía en su autor.
- El repositorio de GitHub debe existir ya: MCPSoftMaker no lo crea.
- Un conflicto de sincronización nunca se fuerza: el intercambio se cancela y el conflicto debe resolverse en un editor.
- El diseño se lee del código cuando se importa un programa. Los cambios hechos después en el código no aparecen en la interfaz.
- Los proyectos C#, Django, Flask, FastAPI, React, Express, Swing y Spring Boot, Tkinter, PySide6, Electron, la versión de escritorio de Avalonia móvil, la PWA, Expo y los proyectos Rust se han compilado o probado. La ventana de Kivy y el proyecto Android Java todavía no se han ejecutado.
- Los Dockerfiles y los flujos de GitHub Actions todavía no se han ejecutado.
- Todavía no se ha instalado ninguna aplicación en un teléfono. El código para Android, iPhone y MAUI móvil compila, pero no se han creado los paquetes para instalar.
- .NET MAUI para ordenador se ha compilado e iniciado en Windows, no en un Mac.
- Los agentes se han probado con servidores Claude y Ollama simulados, no con los servicios reales.
- Un modelo pequeño entrenado imita el estilo de sus textos: no conoce hechos. Los modelos multimodales se usan a través de Ollama, no se crean.
- El servidor REST solo responde al ordenador local y no tiene inicio de sesión. Añada uno, con HTTPS, antes de publicarlo.
- Las bases de datos en servidor se describen en el diseño; Claude Code escribe la conexión.
- Los programas Python que escribe MCPSoftMaker se han probado en Windows, con Python 3.13.
- Los instaladores de PACKAGE se han creado en Windows para los tres sistemas. Los de Windows se han probado: instalar y desinstalar. Los de Linux y macOS no se han iniciado, los de programas Rust no se han creado, y la firma de Apple no se ha probado.

## Almacenamiento y seguridad

Los espacios de trabajo se guardan en `softmaker.db` (SQLite), en la carpeta de datos:

| Sistema | Carpeta de datos |
| --- | --- |
| Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Linux y otros Unix | `~/.local/share/MCPSoftMaker` |
| macOS | `~/Library/Application Support/MCPSoftMaker` |

Defina `MCPSOFTMAKER_DB` para usar otro archivo. Los programas C# y Rust finalizados están al lado, en la carpeta `apps`. No escriba nunca una contraseña en una petición o en una fuente de datos: ninguna de las dos está cifrada. El diseño también se escribe en `.softmaker/DESIGN.md`, en el proyecto, así que se envía a su repositorio de GitHub.

## Estructura

- `src/MCPSoftMaker.Core`: metadatos, archivos de proyecto, paquetes, ejecución, aplicaciones, modelos, agentes, Git, editores y Claude Code. `Portable` y `Templates` contienen el código que se copia en los proyectos.
- `src/MCPSoftMaker`: interfaz Avalonia, y servidor MCP con `--mcp`.
- `Examples`: una carpeta para cada ejemplo, copiada junto al programa.
- `Install`: el instalador gráfico de tipo asistente para Windows, Linux y macOS.
- `Documents`: los documentos en once idiomas, una carpeta para cada traducción. `python build.py` escribe sus archivos PDF.
- `tests/MCPSoftMaker.Tests`: núcleo, paquetes, interfaz (ratón simulado), servidor MCP, código generado y ejemplos. `Screenshots.cs` vuelve a dibujar las imágenes de las guías.

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

Los `GeneratedCodeTests` y los `ExampleRunTests` compilan y ejecutan proyectos reales, y tardan varios minutos. Los segundos necesitan Python 3, y Rust para sus ejemplos. GitHub Actions ejecuta todas las pruebas en Windows, Linux y macOS. Para las pruebas rápidas solamente, añada `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`.
