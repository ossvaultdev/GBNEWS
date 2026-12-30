# MCPSoftMaker: guía de usuario

[English](../UserGuide.md) | [Français](../fr/UserGuide.md) | [Deutsch](../de/UserGuide.md) | [Italiano](../it/UserGuide.md) | **Español** | [Português](../pt/UserGuide.md) | [中文](../zh/UserGuide.md) | [日本語](../ja/UserGuide.md) | [العربية](../ar/UserGuide.md) | [Русский](../ru/UserGuide.md) | [हिन्दी](../hi/UserGuide.md)

> La interfaz y los documentos en inglés son la referencia: las traducciones las escribió Claude y no las han revisado hablantes nativos.

Cómo instalar MCPSoftMaker y después crear, ejecutar, compartir y usar sus programas, paso a paso. Para la descripción de cada página, opción y formato, lea la [guía de referencia](Guide.md).

![La página DESIGN de un proyecto](design.png)

*Un espacio de trabajo: los proyectos, el árbol del diseño, la paleta, la pantalla dibujada y las propiedades.*

## 1. Qué puede hacer con él

MCPSoftMaker crea programas sin que usted escriba su código. Usted dibuja las pantallas, los enlaces y las funciones con una pantalla visual. Claude Code escribe después el código fuente en un proyecto real en su disco, que usted puede ejecutar, probar, modificar y publicar.

Escriba lo que gestiona el programa, vea sus pantallas mientras escribe, pruébelas y haga clic en RUN. MCPSoftMaker escribe por sí mismo el código fuente para los frameworks de C#; Claude Code, o usted, pueden escribir el resto o ir más lejos.

| Usted quiere | Lea |
| --- | --- |
| Instalar el programa | Capítulo 2 |
| Ver funcionar un programa en cinco minutos | Capítulo 3 |
| Crear su propio programa | Capítulos 4 a 7 |
| Guardar, copiar o compartir un proyecto | Capítulo 8 |
| Usar sus programas terminados cada día | Capítulo 9 |
| Trabajar desde una conversación con Claude | Capítulo 10 |
| Resolver un problema | Capítulo 12 |

## 2. Instalar

### 2.1 Qué necesita

| Herramienta | Necesaria para | Comprobar en un terminal |
| --- | --- | --- |
| Windows 10 u 11, Linux con un escritorio gráfico, o macOS | MCPSoftMaker |  |
| SDK de .NET 11, https://dotnet.microsoft.com | Los proyectos C# | `dotnet --version` |
| Git, https://git-scm.com | El historial de cada proyecto | `git --version` |
| Claude Code, o su extensión de Visual Studio Code, con la sesión iniciada | Escribir los programas. Los ejemplos completos no lo necesitan | `claude --version` |

Cada lenguaje necesita sus propias herramientas. Instale solo las que use:

| Lenguaje | Instale |
| --- | --- |
| C# | Nada más. Para .NET MAUI en un ordenador, ejecute una vez como administrador: `dotnet workload install maui-windows` |
| Python | Python 3 desde https://www.python.org |
| TypeScript o JavaScript | Node.js desde https://nodejs.org |
| Java | Un JDK de Java y Maven, https://maven.apache.org |
| Rust | Rust desde https://rustup.rs. En Windows, su instalador ofrece también las herramientas C++ de Visual Studio: acéptelas |
| Android application | Android Studio, que incluye Java y el SDK de Android |
| Local language models | Ollama, https://ollama.com |

**No tiene que instalarlos usted mismo.** Cuando elige un lenguaje ausente, en **NEW PROJECT** o en la lista de **RUN**, una ventana muestra qué falta, quién lo publica, cuánto se descarga aproximadamente y la orden exacta. Haga clic en **INSTALL NOW** para instalarlo, o en **NOT NOW** para seguir sin él: **CREATE PROJECT** y **RUN** funcionan como antes, y **RUN** lo propone de nuevo.

![INSTALL NOW](../images/language-setup.png)

*La ventana muestra lo que se instalará antes de que empiece nada.*

MCPSoftMaker usa winget en Windows, Homebrew en un Mac y el gestor de paquetes del sistema en Linux; su sistema puede pedir su autorización o su contraseña. Si falta esta herramienta, **WEBSITE** abre la página del editor. Las herramientas C++ de Microsoft son grandes: unos 2,5 GB. Esta ventana no instala Android Studio.

Diga a Git quién es usted, una vez por ordenador:

```
git config --global user.name "Your name"
git config --global user.email "you@example.com"
```

### 2.2 Obtener el programa

Descargue el instalador de su sistema de la carpeta [Installation](../../Installation) y siga la [guía de instalación](Installation.md). El código fuente está en un repositorio privado.

**Demostración y clave de licencia.** Estos instaladores contienen la versión normal de MCPSoftMaker. Sin clave de licencia es una demostración: todas las funciones, durante 10 minutos. Después hay que esperar 10 minutos para volver a iniciarla. Los 10 minutos siguen contando con la ventana cerrada, y el servidor MCP los comparte. Sus proyectos quedan guardados, y los programas que usted crea no tienen límite de tiempo. Con una clave de licencia, que se introduce al iniciar, no hay límite de tiempo. Si tiene el programa anterior «MCPSoftMaker Demo», desinstálelo: sus proyectos se conservan.

### 2.3 Instalarlo con un icono

Una vez instalado MCPSoftMaker, inícielo con su icono:

| Sistema | Icono | Carpeta del programa |
| --- | --- | --- |
| Windows | En el escritorio | `%LOCALAPPDATA%\Programs\MCPSoftMaker` |
| Linux y otros Unix | En el menú de aplicaciones. En un terminal: `~/.local/opt/mcpsoftmaker/MCPSoftMaker` | `~/.local/opt/mcpsoftmaker` |
| macOS | En la carpeta Aplicaciones de su carpeta personal | `~/Applications/MCPSoftMaker.app` |

### 2.4 Elegir su idioma

Abra la lista de arriba a la derecha de la ventana: inglés, francés, alemán, italiano, español, portugués, chino, japonés, árabe, ruso o hindi. Toda la interfaz cambia al instante, y su elección se conserva para la próxima vez.

Lo que usted escribe, los ejemplos y los diseños quedan como están. Los documentos dan las palabras de la interfaz en inglés, como en sus imágenes; el apéndice E de cada [guía de referencia](Guide.md) traducida las da en su idioma.

El botón con un pequeño dibujo (sol, luna, nube o estrella), junto a la lista de idiomas, abre los cuatro temas de la ventana: **Light mode** (claro), **Dark mode** (oscuro), **Light blue** (azul claro) y **Dark blue** (azul oscuro). Esta elección también se guarda.

![DESIGN](../images/design-sky.png)

*El tema Light blue.*

![DESIGN](../images/design-night.png)

*El tema Dark blue.*

### 2.5 Conectarlo a Claude Code

Es opcional: permite crear y modificar diseños desde una conversación (capítulo 10).

El instalador lo hace cuando **Claude Code** está marcado. Para hacerlo usted mismo:

```

# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/bin/mcpsoftmaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

Reinicie Claude Code y pida: «abre MCPSoftMaker».

### 2.6 Actualizar

Cierre MCPSoftMaker y las sesiones de Claude Code que lo usan, y después instale la nueva versión.

Sus proyectos se conservan. La base de datos de una versión anterior se actualiza sola en el primer inicio.

### 2.7 Desinstalar

1. Inicie el instalador y haga clic en **Desinstalar**: quita el programa, su icono y el servidor MCP.
2. Para eliminar también la lista de sus proyectos, sus diseños y los programas finalizados, elimine la carpeta de datos: `%LOCALAPPDATA%\MCPSoftMaker` en Windows, `~/.local/share/MCPSoftMaker` en Linux, `~/Library/Application Support/MCPSoftMaker` en macOS. Las carpetas de sus proyectos están en otro lugar y se quedan.

## 3. Primeros pasos: ejecutar un ejemplo en cinco minutos

![La página EXAMPLES](../images/examples.png)

*Los ejemplos, con lo que hay que hacer con cada uno y lo que contiene.*

1. Haga clic en **EXAMPLES**, a la izquierda.
2. Elija **Working programs** en la primera lista y luego **ContactsApi**. La parte derecha explica el ejemplo.
3. Conserve el nombre o escriba el suyo, elija la carpeta local (**local folder**) y haga clic en **IMPORT THIS EXAMPLE**. El proyecto recibe su propia carpeta dentro.
4. Se abre el espacio de trabajo del proyecto. Haga clic en **RUN** en la barra negra y luego en el botón **RUN**.
5. La primera compilación tarda un poco más. Cuando el servidor está listo, aparece **OPEN IN BROWSER**: haga clic en él.
6. Haga clic en **STOP** cuando haya terminado.

Hay 77 ejemplos:

- **WORKING PROGRAM** (30): el código y sus pruebas están incluidos. No necesitan cuenta de Claude.
- **DESIGN** (47): las pantallas, los enlaces, las funciones y los datos están dibujados, y el proyecto empieza con una primera pantalla vacía. Cambie el diseño como quiera y deje que Claude Code escriba el programa (capítulo 6).

Un ejemplo **DESIGN** es una estructura, no un programa terminado. Después de importarlo, abra **CODE AGENT**, haga clic en **WHOLE DESIGN** y luego en **GENERATE** para obtener el programa terminado. MCPSoftMaker se lo recuerda.

![Dos ejemplos en el navegador](../images/example-sites.png)

*Dos ejemplos completos: PollSite (C#, Blazor) y QuizSite (Python, FastAPI).*

Buenos ejemplos para empezar:

| Ejemplo | Usted aprende |
| --- | --- |
| Calculator, TaskList, TextEditor | Cómo se organiza un pequeño programa de escritorio |
| NotesSite, Guestbook | Un sitio web que guarda datos |
| ContactsApi, WeatherStationApi | Una API web y sus pruebas |
| InventoryAdmin | Un sitio con una página de administración. Cree primero su cuenta: vea su guía |
| PointOfSale | Un diseño completo, con una condición que tiene dos caminos |
| DocumentAssistant, ResearchTeam | Un agente de IA en un programa |

La [lista de los ejemplos](../../Examples/README.md) los describe todos (en inglés).

## 4. Crear su propio proyecto

![La página NEW PROJECT](../images/new-project.png)

*NEW PROJECT: el nombre, el lugar, la tecnología y las opciones.*

1. Haga clic en **NEW PROJECT**.
2. Escriba un nombre (**name**): de 2 a 50 letras, cifras, "-" o "_", empezando por una letra.
3. Escriba una descripción (**description**) en una o dos frases. Claude Code la lee: diga quién usa el programa y para qué.
4. Elija la carpeta local (**local folder**). MCPSoftMaker rechaza una carpeta de proyecto que ya contiene algo, así que nada suyo se sobrescribe.
5. Un repositorio de GitHub (**GitHub repository**) es opcional. Debe existir ya, preferiblemente vacío.
6. Elija el lenguaje (**language**), el tipo de proyecto (**type of project**) y el **framework**.
7. Marque las opciones que necesite y haga clic en **CREATE PROJECT**.

El proyecto es un pequeño programa que ya arranca. Puede comprobarlo enseguida: haga clic en **RUN**.

### EASY, SIMPLE o EXPERT

![La vista SIMPLE](../images/new-project-simple.png)

*NEW PROJECT en la vista SIMPLE.*

Tres botones arriba a la derecha de la ventana eligen la vista:

- **EASY** (FÁCIL): Para quien nunca ha hecho un programa. NEW PROJECT solo pide el nombre, lo que gestiona el programa y su tipo. Después, cada página dice para qué sirve, con palabras sencillas, y ofrece el botón **EASY ASSISTANCE**.
- **SIMPLE**: La vista del primer inicio. Solo pide el nombre, la descripción, la carpeta, el lenguaje, el tipo y el almacenamiento, y tiene cinco páginas: DESIGN, LINKS, DATA, CODE AGENT y RUN. MCPSoftMaker elige el resto.
- **EXPERT**: Todas las opciones y todas las páginas. Esta guía describe esta vista.

Puede cambiar en cualquier momento: no se pierde nada, y la elección se guarda para la próxima vez. Deje el puntero dos segundos sobre un framework o un componente para leer para qué sirve. Las opciones de GitHub no están marcadas al principio: márquelas cuando el proyecto esté en GitHub.

### EASY ASSISTANCE

El botón **EASY ASSISTANCE** (AYUDA FÁCIL) abre un asistente que crea con usted en la página abierta, una pregunta cada vez. Está en las nueve páginas: DESIGN, LINKS, FUNCTIONS, DATA, MODELS, AGENTS, CLAUDE TOOLS, CODE AGENT y RUN. El botón solo aparece en la vista EASY.

![EASY](../images/easy.png)

*La vista EASY: la página se explica sola.*

1. Haga clic en **EASY ASSISTANCE** y elija lo que quiere hacer. Una opción que aún no es posible dice lo que falta.
2. Responda a la pregunta, o haga clic en un ejemplo y cámbielo, y después haga clic en **NEXT** (SIGUIENTE). **BACK** (ATRÁS) vuelve a la pregunta anterior.
3. Lea el resumen y haga clic en el botón de abajo a la derecha. Nada cambia en el proyecto antes de este clic.
4. Haga clic en **GO TO THE NEXT PAGE** (IR A LA PÁGINA SIGUIENTE) para seguir, o en **MAKE SOMETHING ELSE HERE** (HACER OTRA COSA AQUÍ) para quedarse.

![EASY ASSISTANCE](../images/easy-assistance.png)

*EASY ASSISTANCE: una pregunta, sus ejemplos y la ayuda de una IA.*

A la derecha, **Ask an AI for help** (Pedir ayuda a una IA) responde a sus preguntas sobre la página. El asistente usa la IA que encuentra en este ordenador: su agente de código o un modelo de Ollama. La IA recibe la descripción de la página y de su programa, los nombres de sus pantallas y tablas y sus respuestas, y no cambia nada. **PUT IT IN THE FIELD** (PONER EN EL CAMPO) copia su propuesta en su respuesta. Sin una IA en este ordenador, la pregunta se copia para la IA de su navegador. El asistente también funciona sin ninguna IA.

### Creación rápida

En **What does the program manage?**, escriba una cosa por línea y después sus campos, o elija un ejemplo de la lista. Las pantallas aparecen al instante a la derecha:

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker adivina los tipos y los enlaces por los nombres: *Date* es una fecha, y *Customer* en *Orders* apunta a *Customers*. Un tipo puede seguir a un nombre, como `Grade real`. Crea las tablas, un menú, una lista y un formulario para cada tabla, y las funciones que buscan, guardan y eliminan; para una API web, las rutas. En un proyecto que ya existe, use **QUICK CREATION** en **DESIGN**.

### ¿Qué tipo y qué framework?

| Usted quiere | Elija |
| --- | --- |
| Un programa para Windows, Linux y Mac | GUI application, C#, Avalonia |
| Un programa para Windows | GUI application, C#, WPF or Windows Forms |
| Un programa rápido en un solo archivo pequeño | Aplicación gráfica, servidor web o API web, en Rust |
| Un programa sencillo en Python | GUI application, Python, Tkinter |
| Un sitio web con poco JavaScript | Web server, C# Razor Pages, or Python Django |
| Páginas que cambian sin recargarse | Web server, Blazor or React |
| Un servicio para otros programas | Web API, ASP.NET Core Minimal API or FastAPI |
| Una aplicación para cualquier teléfono, sin tienda de aplicaciones | Mobile application, C#, Blazor WebAssembly |
| Una aplicación para Android y iPhone | Mobile application, Avalonia, .NET MAUI or Expo |

### Opciones

| Opción | Márquela cuando |
| --- | --- |
| Automated tests<br>Pruebas automáticas | Siempre, si puede: RUN y FINALIZE las usan para comprobar el programa |
| Build on GitHub at each push<br>Compilación en GitHub con cada push | El proyecto está en GitHub |
| Dockerfile | Publicará un servidor web en un contenedor |
| REST API server in C#<br>Servidor de API REST en C# | Otro programa o un teléfono debe usar sus modelos o agentes |
| Ready-made screens<br>Pantallas ya preparadas | Un campo le conviene: ciencia, administración, finanzas, vídeo y audio, juegos |
| AI agents, Claude Code tools<br>Agentes de IA, herramientas de Claude Code | Ya sabe cuáles quiere. Ambos se pueden añadir más tarde |
| Security library<br>Biblioteca de seguridad | Su programa debe cifrar datos, comunicarse por TCP, o usar criptografía poscuántica |
| Obfuscate, Anti-tamper (C#)<br>Ofuscar, Anti-manipulación (C#) | El programa C# terminado debe ocultar sus cadenas y negarse a ejecutarse bajo un depurador |

## 5. Dibujar el programa

Todo se guarda mientras trabaja: no hay botón para guardar.

### 5.1 Pantallas y plugs: DESIGN

1. Elija una pantalla en el árbol **PROJECT**.
2. Arrastre un plug, como un botón o una tabla, desde la **PALETTE** a la pantalla. Un doble clic también lo añade. La lista encima de la paleta elige un campo.
3. Muévalo con el ratón o con las flechas. Tire del cuadrado de la esquina inferior derecha para cambiar su tamaño. **Delete** lo quita.
4. A la derecha, dele un nombre (**name**) claro (`SaveButton`, no `Button7`) y escriba qué hace (**what it does**) en una frase. Esa frase es la que sigue Claude Code.
5. **ADD READY-MADE SCREENS** dibuja las pantallas de todo un campo, que usted cambia después. Cada uno de los doce campos tiene al menos diez conjuntos.

### 5.2 De una pantalla a otra: LINKS

![La página LINKS](../images/links.png)

*LINKS: la primera pantalla abre otras tres.*

1. Arrastre un tipo de pantalla desde la paleta para añadir una pantalla.
2. Tire del punto naranja de una pantalla hasta otra: se crea un enlace.
3. Haga clic en el enlace para darle un nombre y elegir el botón que lo abre.

### 5.3 Qué ocurre: FUNCTIONS

![La página FUNCTIONS](../images/functions.png)

*FUNCTIONS: un evento y luego los pasos. La condición tiene dos caminos, «yes» y «no».*

1. Haga clic en **NEW FUNCTION** y dele un nombre, por ejemplo `SaveCustomer`.
2. Arrastre los pasos desde la paleta y enlácelos, del punto naranja al paso siguiente.
3. Para cada paso, elija a la derecha el objeto que usa y escriba el detalle.
4. Después de una **Condition**, llame a los enlaces `yes` y `no`.
5. Cuando ningún paso sirva, use **Instruction** y descríbalo con sus palabras.

La lista encima del dibujo da todas las funciones del proyecto, y **DELETE FUNCTION** elimina la elegida. DESIGN y LINKS tienen la misma lista para las pantallas y los enlaces.

### 5.4 Datos: DATA

![La página DATA](../images/data.png)

*DATA: una base de datos SQLite y sus tablas.*

Arrastre un tipo de almacenamiento a la zona y describa una tabla en cada línea:

```
Customers: Id integer, Name text, Email text, Active boolean
Orders: Id integer, CustomerId integer, Total real, Day date
```

Los tipos son integer (entero), real (decimal), text (texto), boolean (verdadero o falso) y date (fecha). **CREATE THE FILE** escribe la base de datos SQLite, o el archivo JSON, CSV o XML. Nunca reemplaza un archivo existente.

El editor de las tablas está en el centro de la página:

| Botón | Qué hace |
| --- | --- |
| STRUCTURE | Las tablas y sus campos. |
| CONTENT | Las filas del archivo: leer, añadir, cambiar, eliminar. |
| SQL | Los comandos que crean las tablas, y los suyos propios. |
| READ THE FILE | Trae las tablas del archivo al diseño. |
| UPDATE THE FILE | Adapta la base de datos al diseño. Sus filas se conservan, y antes se hace una copia. |
| WIDE VIEW | Oculta o muestra los paneles junto al editor. |

![El editor de las filas](../images/data-content.png)

*CONTENT: las filas de una tabla, cambiadas en su sitio.*

En el texto de una tabla, estas palabras pueden seguir al tipo de un campo: `key` (clave), `required` (obligatorio), `unique` (único), `default` con un valor, y `references` con otra tabla y su campo:

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

No escriba nunca una contraseña aquí, ni en una petición: estos textos no están cifrados, y el diseño va a GitHub con el proyecto.

Un proyecto puede tener varias bases de datos: haga clic en **NEW DATABASE**. Un campo puede apuntar a una tabla de otra base, y una línea que empieza por `index` acelera la búsqueda por esos campos:

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

La propia base de datos garantiza un enlace dentro de un archivo. En un enlace entre dos bases, lo comprueba el programa. **VIEWER** dibuja todas las bases, sus tablas, sus índices y sus enlaces. **CREATE ITS SCREENS** crea la lista, el formulario y las funciones de las tablas que aún no los tienen.

![VIEWER](../images/viewer.png)

*VIEWER: las tablas de las bases de datos y los enlaces entre ellas.*

### 5.5 Un modelo o un agente

- **MODELS**: un asistente (Scenario, Data, Train, Evaluate, Use) que entrena un modelo pequeño en su ordenador: generación de texto, clasificación de textos, preguntas y respuestas, predicción de un número o grupos de textos. También usa los modelos de Ollama y 24 micromodelos de Microsoft y otras empresas, vuelve a entrenar un modelo y combina varios modelos en uno solo.
- **Micro models**: una lista ofrece 24 modelos pequeños de Microsoft, Google, Meta, IBM y otros, que un ordenador corriente ejecuta con Ollama. **OPEN ITS PAGE** y **OPEN IT IN OLLAMA** abren sus enlaces. Un papel y algunos ejemplos lo convierten en especialista.
- **TRAIN AGAIN OR CHANGE**: un modelo aprende datos nuevos y conserva lo que sabe. El resultado compara las dos versiones con los mismos datos.
- **CARD**: cada modelo tiene sus etiquetas, sus versiones, su calidad medida y su modo de empleo.
- **PLUG IT IN A SCREEN** y **TOOL OF THE AGENTS**: el modelo se convierte en un plug con su propia pantalla, o en una herramienta que llaman los agentes del programa.
- **Combined model**: ponga los modelos en una zona de dibujo y enlace sus cajas. La respuesta de uno va al siguiente, una palabra en un enlace elige el camino, y **VOTE** conserva la respuesta más frecuente. El resultado es un solo modelo.
- **AGENTS** añade un agente de IA. Elija **Assistant** o **Researcher** en **Start from**, cambie sus instrucciones y sus límites, y añádalo.

![MODELS](../images/combine.png)

*MODELS: varios modelos combinados en uno solo.*

Un agente Claude se factura por cada uso, con una clave en la variable `ANTHROPIC_API_KEY`. Un agente Ollama funciona en su ordenador sin ningún coste.

### 5.6 Propiedades y acciones

Las propiedades preparan el trabajo antes de que Claude Code escriba el código, y él las respeta. El botón **ACTIONS**, encima de las propiedades, hace enseguida los trabajos habituales, sin Claude Code. Algunos ejemplos:

| Objeto | PROPERTIES | ACTIONS |
| --- | --- | --- |
| Pantalla | **Title** (Título), **Color theme** (Tema de colores), **First screen** (Primera pantalla), **Sign-in required** (Inicio de sesión obligatorio) | **DUPLICATE** (DUPLICAR), **ADD A SCREEN OPENED BY THIS ONE** (AÑADIR UNA PANTALLA ABIERTA POR ESTA), **WRITE THIS SCREEN WITH AI** (ESCRIBIR ESTA PANTALLA CON IA) |
| Plug | **Data shown** (Dato mostrado), **Required** (Obligatorio), **Format to check** (Formato que comprobar), **Text color** (Color del texto), **Keyboard shortcut** (Atajo de teclado) | **DUPLICATE** (DUPLICAR), **CENTER** (CENTRAR), **FULL WIDTH** (TODO EL ANCHO), **ADD ITS FUNCTION** (AÑADIR SU FUNCIÓN) |
| Enlace | **How it opens** (Cómo se abre), **Transition** (Transición), **Only when** (Solo cuando) | **REVERSE** (INVERTIR), **ADD THE LINK BACK** (AÑADIR EL ENLACE DE VUELTA), **ADD THE BUTTON THAT OPENS IT** (AÑADIR EL BOTÓN QUE LA ABRE) |
| Función y paso | **When it runs** (Cuándo se ejecuta), **Keep the result as** (Guardar el resultado como), **If it fails** (Si falla), **Number of tries** (Número de intentos) | **DUPLICATE** (DUPLICAR), **ADD THE NEXT STEP** (AÑADIR EL PASO SIGUIENTE), **INSERT A STEP** (INSERTAR UN PASO), **ARRANGE THE STEPS** (ORDENAR LOS PASOS) |
| Datos | **First rows to add** (Primeras filas que añadir), **Back up** (Copia de seguridad), **Encrypted connection** (Conexión cifrada) | **DUPLICATE** (DUPLICAR) |

### 5.7 Probar y definir

- **VIEW SCREEN**, **VIEW PAGE** o **VIEW PROCESS**, abajo a la derecha, abre la vista previa en vivo: los botones, las listas y las funciones trabajan con filas de ejemplo en memoria. Nada se escribe en el disco, y la vista previa sigue sus cambios.
- **Start with**, abajo, elige la primera pantalla del programa. **RUN** la abre primero.
- **VIEW**, encima del árbol, muestra la jerarquía del programa desde su primera pantalla: qué abre qué, y las funciones de cada parte.
- **DEFINITION**, abajo a la derecha, o un doble clic o un clic derecho sobre un objeto, abre la ventana con todas sus propiedades, sus enlaces y sus acciones.
- En **LINKS**, el panel enumera las acciones del programa: la pantalla, qué inicia la acción, la acción y la pantalla que se abre. Una pequeña etiqueta en cada enlace dice lo mismo.
- Deje el puntero dos segundos sobre una acción para leer qué hace, y sobre un conjunto de pantallas listas para ver su imagen.
- La línea de abajo propone el paso siguiente, con un botón que lo hace.

![DEFINITION](../images/definition.png)

![VIEW SCREEN](../images/preview.png)

*La vista previa en vivo: el programa funciona antes de que se escriba su código.*

### 5.8 Colores

El botón **COLORS** (COLORES) de DESIGN cambia los colores de las pantallas y de las páginas web, en SIMPLE y en EXPERT:

- Elija un tema: claro, noche, océano, bosque, atardecer, rosa, violeta, arena, pizarra o alto contraste.
- O elija usted el color del fondo, de los textos y de los botones. **On every screen** (en todas las pantallas) cambia todo el programa de una vez.
- Un plug tiene su propio color del texto (**Text color**) y del fondo (**Background color**) en sus propiedades. **USE THESE COLORS EVERYWHERE** los da a los demás de su tipo.

![DESIGN](../images/colors.png)

*DESIGN con los colores Océano.*

Un texto sin color propio sigue siendo legible: MCPSoftMaker elige uno oscuro o claro según su fondo. La vista previa y el programa que escribe MCPSoftMaker usan los mismos colores.

### 5.9 Un dispositivo o un mapa

Para leer una placa como un Arduino por USB:

1. En DESIGN, coloque **SerialConnection**, **SensorGauge** y **SerialMonitor**. O haga clic en **ADD READY-MADE SCREENS** y tome **Sensor station** (Estación de sensores) en Science.
2. En FUNCTIONS, el paso **Read sensor value** toma el número que sigue a un nombre: `temp` en la línea `temp=21.5`.
3. Haga clic en **VIEW SCREEN**: la vista previa usa un dispositivo simulado. En el programa terminado, elija el puerto de su placa, o **Simulator**.

![VIEW SCREEN](../images/devices-preview.png)

*El ejemplo SensorStation en la vista previa, con un dispositivo simulado. Mapa: © OpenStreetMap contributors.*

Para mostrar lugares en un mapa, dé a **MapView** una tabla con latitud, longitud y nombre. El conjunto listo **Places on a map** (Lugares en un mapa), en Administration, lo hace por usted.

![VIEW SCREEN](../images/map-preview.png)

*El ejemplo PlacesMap. Mapa: © OpenStreetMap contributors.*

## 6. Hacer que Claude Code escriba el programa

![La página CODE AGENT](../images/claude-code.png)

*CODE AGENT: su petición y luego la respuesta.*

1. Abra **CODE AGENT**.
2. Haga clic en **WHOLE DESIGN** para pedir todo el programa, o escriba una petición más pequeña, como: «Escribe la función Checkout y sus pruebas».
3. Haga clic en **GENERATE**. Claude Code lee el diseño, escribe los archivos, compila y prueba.
4. Lea su respuesta: dice qué funciona y qué falta.
5. Abra **RUN** y pruebe el programa (capítulo 7).

Consejos:

- Pida una función cada vez. El resultado es más fácil de comprobar y cuesta menos.
- Diga lo que espera: «Un nombre vacío debe rechazarse con un mensaje».
- **STOP** termina el trabajo. Los archivos ya escritos se conservan.
- Lea el código antes de publicarlo.

Claude Code puede cambiar los archivos del proyecto y ejecutar sus comandos de compilación, pruebas y paquetes. Cualquier otro comando se rechaza. Usa su cuenta de Claude y sus límites.

### Elegir el agente

La lista **Agent that writes the code** (Agente que escribe el código), a la izquierda de cada página, elige el agente. Puede cambiarlo en cualquier momento: el diseño y el código se quedan, y el agente siguiente continúa a partir de ellos.

Algunos agentes solo pueden trabajar si tienen permiso para ejecutar cualquier comando sin preguntar. MCPSoftMaker no los inicia hasta que usted marca la casilla que lo permite. Hágalo solo en un proyecto que pueda recuperar con Git.

ChatGPT, Le Chat, Claude, Gemini, Copilot, DeepSeek, Grok, Perplexity, Qwen y Kimi también se pueden usar como páginas web. No pueden leer su carpeta: MCPSoftMaker copia la petición y el diseño, usted los pega en la página y después pone los archivos de la respuesta en la carpeta del código fuente.

Los demás agentes se inician como indicaba la documentación de sus fabricantes en diciembre de 2026, y pueden cambiar.

La tabla de los agentes, con su instalación, está en el capítulo 11 de la [guía de referencia](Guide.md).

### Sin Claude Code

En un proyecto C#, **RUN** escribe el programa a partir del diseño antes de iniciarlo, y **WRITE THE PROGRAM** lo hace en cualquier momento. No hace falta ninguna IA ni cuenta. Funciona con Avalonia (ordenador y móvil), WPF, Windows Forms, Razor Pages, MVC, Blazor Server, Minimal API, Controllers y FastEndpoints, y con SQLite, JSON y CSV.

| Carpeta | Contenido |
| --- | --- |
| `src/<Name>/Designed` | Lo que escribe MCPSoftMaker: tablas, pantallas, enlaces, funciones, rutas. Se vuelve a escribir tras cada cambio del diseño. Un archivo que usted cambia aquí se conserva tal cual |
| `src/<Name>/Custom` | Lo que es suyo: quién puede iniciar sesión, plugs especiales, pasos especiales. Se escribe una vez y después nunca se modifica |
| `tests/<Name>.Tests/DesignTests.cs` | Las pruebas del diseño |

La lista bajo los botones dice qué queda por completar, con el archivo. Una condición o un cálculo debe ser una fórmula, como `Stock > 0` o `Price * Quantity`: una frase se convierte en una pregunta al usuario. Todo lo que exige iniciar sesión o un rol sigue cerrado hasta que usted escriba quién tiene derecho en `AppRights.cs`. Para los demás lenguajes, para .NET MAUI y Blazor WebAssembly, y para los archivos XML y los servidores de bases de datos, use Claude Code o su editor.

**También Python.** Lo mismo funciona con Tkinter, Flask, Bottle y FastAPI (páginas o rutas), con el Python del equipo (3.10 o posterior). Las carpetas son entonces `app/designed` y `app/custom`, y las pruebas están en `tests/test_designed.py`.

El programa sigue también estas propiedades: **First rows to add**, **Value at the start**, **Started by Enter** y **Keyboard shortcut**.

## 7. Ejecutar, probar y finalizar

![La página RUN](../images/run.png)

*RUN: las pruebas de una API web han pasado.*

Puede abrir **RUN** en cualquier momento, desde el primer minuto del proyecto.

| Botón | Qué hace |
| --- | --- |
| RUN | Compila e inicia el programa. La primera vez también instala los paquetes de un proyecto Python o Node.js, dentro de su carpeta |
| TEST | Ejecuta las pruebas automáticas |
| STOP | Termina el programa. Cerrar su ventana hace lo mismo |
| PACKAGE | Crea los instaladores del programa para Windows, Linux y macOS |
| OPEN IN BROWSER | Aparece cuando un programa web está listo |
| ASK AI TO FIX | Aparece tras un fallo. Prepara una petición con el final de la salida: léala y haga clic en GENERATE |

Si el proyecto tiene un servidor de API REST, la lista a la izquierda de **RUN** elige qué iniciar.

Mientras un programa funciona, su espacio de trabajo sigue abierto: deténgalo antes de abrir otra página.

### Finalizar

Cuando el programa está listo:

1. Escriba una versión (**version**), como `1.0`, y qué hay de nuevo en ella.
2. Haga clic en **FINALIZE**. Primero se ejecutan las pruebas: si una falla, no se finaliza nada.
3. El programa aparece en **APPLICATIONS** (capítulo 9).

Si pidió la ofuscación o la anti-manipulación, un programa C# se endurece aquí: sus cadenas se ocultan sobre una copia, así su propio código fuente nunca se modifica, y el programa terminado se niega a ejecutarse bajo un depurador y se sella con su propio hash.

Una aplicación para teléfono no se puede finalizar, porque funciona en un teléfono. La PWA y la versión de ordenador de una aplicación móvil Avalonia sí.

### El mismo programa en otro lenguaje

La primera lista de **RUN** contiene todos los frameworks que hacen el mismo tipo de programa, el del proyecto primero. Para una ventana C#, elija por ejemplo **Python - Tkinter** y haga clic en **RUN**: el programa se escribe, se compila y se inicia en `versions/<framework>`. El diseño y los datos son los mismos, y el primer programa no cambia.

![RUN](../images/run-language.png)

*RUN: el mismo diseño, listo para iniciarse en Python.*

MCPSoftMaker escribe todo el programa en C# y en Python, con los frameworks citados en el capítulo 6. Para los demás escribe los primeros archivos, y **WRITE WITH AI** prepara la petición. **FINALIZE** actúa solo sobre el lenguaje del proyecto.

### Dar el programa a otras personas: PACKAGE

**PACKAGE**, a la derecha de **STOP**, crea instaladores. Tienen las mismas páginas que el instalador de MCPSoftMaker, en once idiomas: instalar, reparar y desinstalar.

![PACKAGE](../images/package.png)

*PACKAGE: los sistemas, los textos del instalador y la firma.*

1. Elija **WINDOWS**, **LINUX**, **MACOS** o los tres a la vez.
2. Compruebe el nombre, la versión, el editor, el aviso que aceptar y el icono.
3. Elija una firma si tiene un certificado y haga clic en **CREATE**. Las pruebas no se ejecutan, salvo si marca **Run the tests of the program first**. No aparece ninguna ventana de consola durante la instalación ni al iniciar el programa. En un programa C#, marque **Encrypt the strings in the source code** para cifrar los textos del programa (AES-256-GCM). Se hace en una copia: su código fuente no cambia. Las constantes, los atributos y los textos compuestos (`$"…"`) siguen siendo legibles.

| Programa | Sistemas | Lo que necesita su usuario |
| --- | --- | --- |
| C# | Windows, Linux, macOS (WPF y Windows Forms: solo Windows) | Nada |
| Python | Windows, Linux, macOS | Python 3.10 o posterior, e Internet en el primer inicio para sus paquetes |
| Rust | El sistema de su equipo | Nada |
| Otros lenguajes, teléfonos | Ninguno | Elija C# o Python en RUN: el diseño es el mismo |

Los instaladores y su `SHA256SUMS` están en `dist/installers` del proyecto, o en la carpeta que elija. Sus datos, sus archivos `.env` y las pruebas no se incluyen. Un programa instalado guarda sus datos en la carpeta de su usuario, y desinstalarlo no los borra. Para crear un instalador hace falta el SDK de .NET, también para un programa Python.

**Firma.** En Windows, un certificado del equipo (también el de una tarjeta o de un servicio en línea como SimplySign) o un archivo PFX firma el programa y su instalador, con un sello de tiempo. La contraseña nunca se guarda. Para Linux, GnuPG escribe una firma junto al instalador. Para macOS, la firma solo se hace en un Mac.

## 8. Gestionar sus proyectos

![La página PROJECTS](../images/projects.png)

*PROJECTS: todos los proyectos de la base de datos, con su estado.*

Haga clic en **PROJECTS** y elija un proyecto. El cuadro de búsqueda encuentra un nombre, un grupo, un framework o un estado.

| Botón | Qué hace | Qué no hace |
| --- | --- | --- |
| OPEN | Abre el espacio de trabajo. Un doble clic también lo hace |  |
| DUPLICATE | Copia el diseño y los archivos en una carpeta nueva, junto al original | La copia no tiene repositorio de GitHub |
| RENAME | Cambia el nombre en MCPSoftMaker | La carpeta y los nombres en el código siguen iguales |
| EXPORT | Escribe un solo archivo `.softmaker` con el diseño y el código fuente | Los secretos y los archivos que Git ignora quedan fuera |
| EXPORT DESIGN ONLY | Escribe un archivo pequeño sin el código fuente |  |
| REMOVE | Elimina el proyecto de la base de datos, con su programa finalizado | Los archivos del proyecto y GitHub no se tocan |
| DELETE | Elimina para siempre el diseño, la carpeta del proyecto y su repositorio en GitHub, después de una confirmación | Nada puede recuperarlos. Para eliminar el repositorio, su sesión de GitHub necesita el derecho `delete_repo`; si no, se abre la página del repositorio |

| Estado | Significado |
| --- | --- |
| IN PROGRESS | Está trabajando en él |
| LOCKED | Su diseño no se puede cambiar. UNLOCK está en su espacio de trabajo |
| FINALIZED 1.0 | Esta versión está en APPLICATIONS |
| FOLDER MISSING | Su carpeta se movió o se eliminó. Todavía puede exportar su diseño, o quitarlo |

### Dar un proyecto a alguien

1. Elija el proyecto y haga clic en **EXPORT**. La barra inferior enumera los archivos que quedan fuera porque pueden contener secretos.
2. Envíe el archivo `.softmaker`.
3. La otra persona hace clic en **PROJECTS**, **IMPORT A PROJECT**, elige el archivo y luego un nombre.

Un proyecto contiene código que se ejecuta en su ordenador. Importe y ejecute solo los proyectos de personas de confianza, y lea **CLAUDE TOOLS** cuando la barra inferior le diga que el proyecto contiene hooks o servidores MCP.

### Importar un programa hecho fuera de MCPSoftMaker

1. En **PROJECTS**, haga clic en **IMPORT A PROGRAM** y elija su carpeta.
2. MCPSoftMaker reconoce el lenguaje y el framework, y dice si el programa es compatible. Compruebe el framework y confirme.
3. El programa se copia en un proyecto nuevo. Su código se lee, nunca se ejecuta, y el diseño se rellena: las pantallas en **DESIGN**, los enlaces en **LINKS**, las funciones en **FUNCTIONS**, las tablas en **DATA** y los modelos en **MODELS**.
4. Compruebe el diseño y cámbielo. **WHOLE DESIGN**, en **CODE AGENT**, lo envía después al agente.

Una parte que no se reconoce se queda en el código: dibújela en **DESIGN**, o pregunte al agente.

### Hacer una copia de seguridad

Use **EXPORT** antes de un cambio grande o antes de quitar un proyecto. Para guardarlo todo, copie también la carpeta de datos (capítulo 2.7) con MCPSoftMaker cerrado.

## 9. Usar sus aplicaciones

![La página APPLICATIONS](../images/applications.png)

*APPLICATIONS: una API web está funcionando.*

Haga clic en **APPLICATIONS**. La lista muestra cada programa finalizado, su versión, sus notas y cuándo se inició por última vez.

| Botón | Qué hace |
| --- | --- |
| LAUNCH | Inicia el programa. Un programa con ventana se abre por su cuenta y sigue abierto cuando se cierra MCPSoftMaker |
| STOP | Lo cierra |
| OPEN IN BROWSER | Abre la página de un programa web |
| OPEN WORKSPACE | Va a su diseño |
| NEW VERSION | Abre RUN, donde FINALIZE reemplaza esta versión |
| REMOVE | Lo quita de la lista. El proyecto se conserva |

- Un programa web se detiene cuando cierra MCPSoftMaker.
- Dos programas web C# o Rust pueden funcionar juntos: el segundo recibe otro puerto por sí solo.
- Los archivos que un programa C# o Rust escribió en su propia carpeta se conservan cuando finaliza una versión nueva. **REMOVE** los elimina.
- Un programa Python, Node.js o Java se inicia desde la carpeta de su proyecto: no mueva esa carpeta.

## 10. Trabajar desde una conversación con Claude

Cuando MCPSoftMaker está conectado a Claude Code (capítulo 2.5), pida con sus palabras. La ventana abierta muestra cada cambio en menos de dos segundos.

| Usted dice | Qué ocurre |
| --- | --- |
| «Abre MCPSoftMaker» | Se abre la ventana |
| «¿Qué ejemplos de MCPSoftMaker tratan de finanzas?» | Claude lee la lista |
| «Importa el ejemplo BankApi en C:\Projects como MyBank» | Se crea el proyecto |
| «Crea un proyecto WPF llamado Shop con un espacio de trabajo para las ventas» | Se crean el proyecto y sus pantallas |
| «Añade una base de datos SQLite con clientes y pedidos» | Los datos aparecen en DATA |
| «Duplica Shop como ShopTest», «Exporta Shop a D:\Backup\shop.softmaker» | El proyecto se copia o se exporta |
| «/softmaker work», en el repositorio GBNEWS | Claude hace las peticiones que usted dejó con LEAVE FOR THE AGENT |

## 11. Enviar su proyecto a GitHub

1. Cree un repositorio vacío en GitHub.
2. Escriba su dirección en **NEW PROJECT**.
3. Haga clic en **SYNCHRONIZE**: sus cambios se registran, se reciben los de GitHub y luego se envían los suyos. Sin repositorio, solo se registra una versión local.

Si las mismas líneas cambiaron en ambos lados, el intercambio se cancela y no se pierde nada. Resuelva el conflicto en su editor y sincronice de nuevo.

## 12. Resolver un problema

| Mensaje o situación | Solución |
| --- | --- |
| Close MCPSoftMaker... before installing<br>Cierre MCPSoftMaker... antes de instalar | Cierre la ventana y las sesiones de Claude Code que lo usan |
| Claude Code was not found<br>No se encontró Claude Code | Instale Claude Code o su extensión de Visual Studio Code e inicie sesión |
| Python, npm, Maven or Rust was not found<br>No se encontró Python, npm, Maven o Rust | Instale la herramienta del lenguaje (capítulo 2.1) y reinicie MCPSoftMaker |
| No example was found<br>No se encontró ningún ejemplo | Instale de nuevo: los ejemplos se copian junto al programa |
| The project folder is not empty<br>La carpeta del proyecto no está vacía | Elija otro nombre u otra carpeta |
| A project is already named...<br>Ya hay un proyecto llamado... | Elija otro nombre, o cambie el del primero en PROJECTS |
| The workspace is locked<br>El espacio de trabajo está bloqueado | Haga clic en UNLOCK en su encabezado |
| RUN: a port or an address is already in use<br>RUN: un puerto o una dirección ya está en uso | Otro programa lo usa. Deténgalo, en APPLICATIONS o en su propia ventana |
| RUN: the build fails<br>RUN: la compilación falla | Haga clic en ASK AI TO FIX, o abra el editor |
| A test fails, the application was not finalized<br>Falla una prueba, la aplicación no se finalizó | Corrija el programa y finalice de nuevo |
| The previous version is still running<br>La versión anterior sigue funcionando | Cierre el programa y finalice de nuevo |
| The package is damaged, or was not exported by MCPSoftMaker<br>El paquete está dañado, o no lo exportó MCPSoftMaker | Exporte el proyecto de nuevo: el archivo pudo cortarse durante la transferencia |
| This package was made by a newer version<br>Este paquete se hizo con una versión más nueva | Actualice MCPSoftMaker (capítulo 2.6) |
| Git asks for a name and an e-mail<br>Git pide un nombre y un correo electrónico | Vea el capítulo 2.1 |
| An Ollama model does not answer<br>Un modelo de Ollama no responde | Inicie Ollama y descargue el modelo, por ejemplo `ollama pull llama3.2` |
| A Claude agent does not start<br>Un agente Claude no se inicia | Defina `ANTHROPIC_API_KEY` e inicie el programa de nuevo |
| The build runs out of memory<br>La compilación se queda sin memoria | Cierre otros programas |

## 13. Buenas costumbres

- Pruebe el programa en **RUN** después de cada petición a Claude Code.
- Use **DUPLICATE** con un proyecto antes de probar un cambio grande.
- Guarde los secretos en variables de entorno, nunca en un diseño, una petición o el código.
- Añada un inicio de sesión y HTTPS antes de publicar un programa web para otras personas.
- Una IA puede equivocarse: compruebe los resultados que importan.
