# MCPSoftMaker: guía de referencia

[English](../Guide.md) | [Français](../fr/Guide.md) | [Deutsch](../de/Guide.md) | [Italiano](../it/Guide.md) | **Español** | [Português](../pt/Guide.md) | [中文](../zh/Guide.md) | [日本語](../ja/Guide.md) | [العربية](../ar/Guide.md) | [Русский](../ru/Guide.md) | [हिन्दी](../hi/Guide.md)

> La interfaz y los documentos en inglés son la referencia: las traducciones las escribió Claude y no las han revisado hablantes nativos.

La descripción de MCPSoftMaker: cada página y opción, cómo funciona por dentro, sus archivos, sus formatos y sus límites. Para instalarlo y aprender a usarlo paso a paso, lea la [guía de usuario](UserGuide.md).

![Un espacio de trabajo](design.png)

*Un espacio de trabajo: los proyectos y las páginas a la izquierda, luego el árbol, la paleta, la zona de dibujo y las propiedades.*

## 1. Visión general

MCPSoftMaker es dos programas en uno:

Escriba lo que gestiona el programa, vea sus pantallas mientras escribe, pruébelas y haga clic en RUN. MCPSoftMaker escribe por sí mismo el código fuente para los frameworks de C#; Claude Code, o usted, pueden escribir el resto o ir más lejos.

- una **aplicación de escritorio**, donde usted dibuja un programa con una pantalla visual;
- un **servidor MCP** para Claude Code, iniciado con `--mcp`, con el que Claude lee y cambia los mismos diseños.

Ambos trabajan con la misma base de datos SQLite. La ventana busca los cambios y muestra lo que Claude ha hecho en menos de dos segundos.

### Del dibujo al programa

1. **Crear** o **importar**: MCPSoftMaker escribe un proyecto real en el disco, con un pequeño programa que arranca y un repositorio Git.
2. **Dibujar**: las pantallas, los enlaces, las funciones y los datos se guardan en la base de datos.
3. **Describir**: el diseño también se escribe como texto en `.softmaker/DESIGN.md`, dentro del proyecto.
4. **Generar**: Claude Code lee este archivo y escribe el código fuente.
5. **Ejecutar y probar**: el programa se inicia desde la página RUN, en cualquier momento.
6. **Finalizar**: el programa se prueba, se compila y se añade a APPLICATIONS.
7. **Exportar**: el proyecto se convierte en un solo archivo, para guardar o compartir.

El proyecto nunca depende de MCPSoftMaker: es un proyecto normal, con su propio README y sus comandos.

### Las páginas

| Lugar | Página | Función |
| --- | --- | --- |
| Izquierda | NEW PROJECT | Crea un proyecto |
| Izquierda | PROJECTS | Abre, duplica, cambia el nombre, exporta, importa y quita los proyectos |
| Izquierda | EXAMPLES | Importa un proyecto ya preparado |
| Izquierda | APPLICATIONS | Inicia y gestiona los programas finalizados |
| Espacio de trabajo | DESIGN | Coloca los plugs en una pantalla |
| Espacio de trabajo | LINKS | Enlaza las pantallas, páginas o recursos |
| Espacio de trabajo | FUNCTIONS | Describe qué ocurre, paso a paso |
| Espacio de trabajo | DATA | Describe bases de datos y archivos |
| Espacio de trabajo | MODELS | Crea un modelo de lenguaje pequeño o usa uno grande |
| Espacio de trabajo | AGENTS | Añade agentes de IA al programa |
| Espacio de trabajo | CLAUDE TOOLS | Da herramientas a Claude Code para este proyecto |
| Espacio de trabajo | CODE AGENT | Hace escribir el programa |
| Espacio de trabajo | RUN | Inicia, prueba y finaliza el programa |

Una página que está trabajando conserva su lugar: MCPSoftMaker le pide que detenga el trabajo, o que espere, antes de abrir otra página.

## 2. El espacio de trabajo

| Zona | Función |
| --- | --- |
| Lista de la izquierda | Los proyectos, filtrados por grupo |
| Barra negra | Las pestañas |
| Encabezado | Número, grupo, nombre, framework y carpeta, y luego OPEN EDITOR, SOURCE FOLDER, SYNCHRONIZE y LOCK |
| EASY, SIMPLE, EXPERT | La vista: guiada para un principiante, solo lo que necesita un programa pequeño, o todo. Arriba a la derecha |
| EASY ASSISTANCE | Abre el asistente de la página: una pregunta cada vez, con ejemplos y la ayuda de una IA (solo en la vista EASY) |
| Lista de idiomas | El idioma de la interfaz, arriba a la derecha |
| PROJECT | El árbol de todo el proyecto. Un clic abre el objeto en la pestaña correcta |
| PALETTE | Lo que puede arrastrar a la zona de dibujo. La lista de arriba elige un campo. Arrastre su borde derecho para ensancharla y leer los nombres largos. Cada campo tiene al menos ocho plugs o pasos |
| Lista encima del dibujo | Elige una pantalla en DESIGN, un enlace en LINKS o una función en FUNCTIONS. Al lado, DELETE SCREEN, DELETE LINK o DELETE FUNCTION elimina el objeto elegido |
| Show the links<br>Ver los enlaces | Muestra u oculta las líneas entre los plugs en DESIGN |
| PROPERTIES | Los ajustes del objeto elegido. Un valor se guarda al salir del campo o al pulsar Intro. La lista de encima elige un plug de la pantalla, y ACTIONS hace los trabajos habituales |
| Lista encima de las propiedades | Los objetos de la página abierta: los plugs de la pantalla, los objetos del enlace, los pasos de la función, los datos o los modelos. Las propiedades y las acciones siguen su elección. Está en DESIGN, LINKS, FUNCTIONS, DATA y MODELS |
| Barra inferior | El resultado de la última acción, o el motivo de un rechazo |

Elija el nombre del proyecto, en lo alto del árbol, para cambiar su grupo y su descripción, mostrar la cuadrícula, pedir confirmación antes de cada eliminación o sincronizar después de cada generación.

**LOCK** rechaza cualquier cambio del diseño, también de Claude.

### El idioma de la interfaz

La interfaz empieza en inglés. La lista de arriba a la derecha la cambia al instante a francés, alemán, italiano, español, portugués, chino, japonés, árabe, ruso o hindi. La elección se conserva para la próxima vez.

Una traducción ocupa el lugar de su texto en inglés, y se escribe un poco más pequeña cuando es más larga: cada página conserva la misma disposición en todos los idiomas.

Lo que usted escribe, el contenido de los ejemplos, los diseños de la base de datos, las respuestas del servidor MCP y la salida de los programas no se traducen.

## 3. NEW PROJECT

![NEW PROJECT](../images/new-project.png)

*NEW PROJECT.*

| Campo | Regla |
| --- | --- |
| Name<br>Nombre | De 2 a 50 letras, cifras, "-" o "_", empezando por una letra. Algunos nombres, como System, están reservados. Será el nombre de la carpeta y del código |
| Description<br>Descripción | Texto libre, que lee Claude Code |
| Workspace group<br>Grupo de espacios de trabajo | Ordena la lista de la izquierda |
| Author, Project license<br>Autor, licencia del proyecto | MIT, Proprietary (propietaria) o None (ninguna). Las dos primeras escriben un archivo LICENSE |
| Local folder<br>Carpeta local | El proyecto recibe su propia carpeta dentro. Una carpeta que contiene algo se rechaza |
| GitHub repository<br>Repositorio de GitHub | Opcional. Debe existir. Si ya contiene un programa, sus archivos se conservan |
| Screen system<br>Sistema de pantallas | Ventanas independientes, MDI o espacios de trabajo para una aplicación de escritorio; pantallas una sobre otra, o pestañas abajo, para un teléfono |
| Main data storage<br>Almacenamiento principal de datos | SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV o XML |
| Optional components<br>Componentes opcionales | Bibliotecas que Claude Code añade cuando escribe el programa. «Free only» oculta las de pago. Deje el puntero sobre un componente para leer para qué sirve |
| Security<br>Seguridad | La biblioteca de seguridad propia, y para C# la ofuscación de las cadenas y la protección anti-manipulación |
| Editor | Visual Studio Code, Cursor, Visual Studio o Rider, encontrado en el ordenador. Las extensiones del lenguaje se instalan en los dos primeros |

### Creación rápida

En **What does the program manage?**, escriba una cosa por línea y después sus campos, o elija un ejemplo de la lista. Las pantallas aparecen al instante a la derecha:

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker adivina los tipos y los enlaces por los nombres: *Date* es una fecha, y *Customer* en *Orders* apunta a *Customers*. Un tipo puede seguir a un nombre, como `Grade real`. Crea las tablas, un menú, una lista y un formulario para cada tabla, y las funciones que buscan, guardan y eliminan; para una API web, las rutas. En un proyecto que ya existe, use **QUICK CREATION** en **DESIGN**.

### Qué se escribe

| Archivo | Contenido |
| --- | --- |
| `src/<Name>` | El código fuente (`app` en Python, `src` en TypeScript, Java y Rust) |
| `tests` | Las pruebas automáticas, si se eligen |
| `README.md` | Los comandos para iniciar y probar el programa |
| `.gitignore`, `.gitattributes`, `.editorconfig` | Los ajustes de Git y de los editores |
| `.github/workflows` | La compilación en GitHub, si se elige |
| `Dockerfile` | Para un servidor, si se elige |
| `.softmaker/DESIGN.md` | El diseño como texto |

La primera versión se registra en Git enseguida.

### Partes en C# añadidas a un proyecto

| Proyecto | Contenido |
| --- | --- |
| `<Name>.Models` | Los modelos entrenados y los clientes de Ollama, sin ningún paquete |
| `<Name>.Agents`, `<Name>.AgentApp` | Los agentes de IA, y un programa para ejecutarlos en un terminal |
| `<Name>.Api` | El servidor REST para los otros dos |
| `<Name>.Security` | La biblioteca de seguridad propia: cifrados, TCP y el ML-KEM poscuántico, sin ningún paquete |

Un programa C# las usa directamente. Un programa Python, TypeScript, Java o Rust las usa a través del servidor REST. La biblioteca de seguridad también está escrita para Rust, como un módulo `security` en el proyecto.

## 4. DESIGN

![Una pantalla móvil](../images/mobile.png)

*DESIGN: una aplicación móvil, con los plugs de un teléfono.*

Un **plug** es un control de una pantalla, o una petición de una API web.

En la paleta, cada plug, paso y tipo lleva un pequeño icono que recuerda lo que hace; el icono se omite donde apretaría la etiqueta.

| Acción | Cómo |
| --- | --- |
| Añadir | Arrástrelo desde la paleta, haga doble clic en él o pulse Intro sobre él |
| Mover | Ratón o flechas. Las posiciones siguen una cuadrícula |
| Cambiar su tamaño | Tire del cuadrado de abajo a la derecha |
| Eliminar | Tecla Supr, o DELETE |
| Enlazar dos plugs | Tire del punto naranja del primero hasta el segundo. Se crea una función con ambos |
| Añadir todo un campo | ADD READY-MADE SCREENS: las pantallas, sus enlaces y sus funciones. Cada uno de los doce campos tiene al menos diez conjuntos. |

| Tipo de proyecto | Tipos de pantallas |
| --- | --- |
| GUI application | Window, MDI container, MDI child, Workspace, Dialog |
| Web server | Page, Layout, Partial |
| API web | Resource |
| Mobile application | Screen, Tab, Modal |

El nombre (**name**) de un plug será un nombre en el código: letras, cifras y "_", empezando por una letra, una sola vez en cada pantalla. **Text** es lo que ve el usuario: para una tabla, las columnas separadas por "|"; para una petición, su ruta. **What it does** es la instrucción para Claude Code.

Los nombres de los plugs de cada campo están en el apéndice B.

### Propiedades y acciones

Las propiedades preparan el trabajo antes de que Claude Code escriba el código, y él las respeta. El botón **ACTIONS**, encima de las propiedades, hace enseguida los trabajos habituales, sin Claude Code. Algunos ejemplos:

| Objeto | PROPERTIES | ACTIONS |
| --- | --- | --- |
| Pantalla | **Title** (Título), **Color theme** (Tema de colores), **First screen** (Primera pantalla), **Sign-in required** (Inicio de sesión obligatorio) | **DUPLICATE** (DUPLICAR), **ADD A SCREEN OPENED BY THIS ONE** (AÑADIR UNA PANTALLA ABIERTA POR ESTA), **WRITE THIS SCREEN WITH AI** (ESCRIBIR ESTA PANTALLA CON IA) |
| Plug | **Data shown** (Dato mostrado), **Required** (Obligatorio), **Format to check** (Formato que comprobar), **Text color** (Color del texto), **Keyboard shortcut** (Atajo de teclado) | **DUPLICATE** (DUPLICAR), **CENTER** (CENTRAR), **FULL WIDTH** (TODO EL ANCHO), **ADD ITS FUNCTION** (AÑADIR SU FUNCIÓN) |
| Enlace | **How it opens** (Cómo se abre), **Transition** (Transición), **Only when** (Solo cuando) | **REVERSE** (INVERTIR), **ADD THE LINK BACK** (AÑADIR EL ENLACE DE VUELTA), **ADD THE BUTTON THAT OPENS IT** (AÑADIR EL BOTÓN QUE LA ABRE) |
| Función y paso | **When it runs** (Cuándo se ejecuta), **Keep the result as** (Guardar el resultado como), **If it fails** (Si falla), **Number of tries** (Número de intentos) | **DUPLICATE** (DUPLICAR), **ADD THE NEXT STEP** (AÑADIR EL PASO SIGUIENTE), **INSERT A STEP** (INSERTAR UN PASO), **ARRANGE THE STEPS** (ORDENAR LOS PASOS) |
| Datos | **First rows to add** (Primeras filas que añadir), **Back up** (Copia de seguridad), **Encrypted connection** (Conexión cifrada) | **DUPLICATE** (DUPLICAR) |

### Probar y definir

- **VIEW SCREEN**, **VIEW PAGE** o **VIEW PROCESS**, abajo a la derecha, abre la vista previa en vivo: los botones, las listas y las funciones trabajan con filas de ejemplo en memoria. Nada se escribe en el disco, y la vista previa sigue sus cambios.
- **Start with**, abajo, elige la primera pantalla del programa. **RUN** la abre primero.
- **VIEW**, encima del árbol, muestra la jerarquía del programa desde su primera pantalla: qué abre qué, y las funciones de cada parte.
- **DEFINITION**, abajo a la derecha, o un doble clic o un clic derecho sobre un objeto, abre la ventana con todas sus propiedades, sus enlaces y sus acciones.
- En **LINKS**, el panel enumera las acciones del programa: la pantalla, qué inicia la acción, la acción y la pantalla que se abre. Una pequeña etiqueta en cada enlace dice lo mismo.
- Deje el puntero dos segundos sobre una acción para leer qué hace, y sobre un conjunto de pantallas listas para ver su imagen.
- La línea de abajo propone el paso siguiente, con un botón que lo hace.

![VIEW SCREEN](../images/preview.png)

*La vista previa en vivo: el programa funciona antes de que se escriba su código.*

### Colores

El botón **COLORS** (COLORES) de DESIGN cambia los colores de las pantallas y de las páginas web, en SIMPLE y en EXPERT:

- Elija un tema: claro, noche, océano, bosque, atardecer, rosa, violeta, arena, pizarra o alto contraste.
- O elija usted el color del fondo, de los textos y de los botones. **On every screen** (en todas las pantallas) cambia todo el programa de una vez.
- Un plug tiene su propio color del texto (**Text color**) y del fondo (**Background color**) en sus propiedades. **USE THESE COLORS EVERYWHERE** los da a los demás de su tipo.

![DESIGN](../images/colors.png)

*DESIGN con los colores Océano.*

Un texto sin color propio sigue siendo legible: MCPSoftMaker elige uno oscuro o claro según su fondo. La vista previa y el programa que escribe MCPSoftMaker usan los mismos colores.

## 5. LINKS

![LINKS](../images/links.png)

*LINKS: el mapa de las pantallas.*

Cada caja es una pantalla, con su número de plugs. Un enlace significa «abre». Tiene una etiqueta y, en **Opened by**, el plug que lo hace. Un mapa con una columna por cada número de clics es fácil de leer.

## 6. FUNCTIONS

![FUNCTIONS](../images/functions.png)

*FUNCTIONS: los pasos de Checkout.*

Una función empieza con un **Event** y continúa por sus enlaces. Cada paso tiene un tipo (**kind**), un objeto (**object**) del proyecto y un detalle (**detail**). El campo **Objects of the project** de la paleta contiene sus pantallas, plugs, datos, modelos y agentes.

Una **Condition** tiene dos enlaces, llamados «yes» y «no». Un bucle (**Loop**) repite los pasos que siguen. **Instruction** acepta cualquier frase. **WRITE WITH AI** prepara la petición para la función que se ve. Todos los pasos están en el apéndice C.

## 7. DATA

![DATA](../images/data.png)

*DATA.*

| Tipo | Dónde | CREATE THE FILE |
| --- | --- | --- |
| SQLite | Archivo del proyecto | Crea la base de datos y sus tablas |
| JSON, CSV, XML | Archivo del proyecto | Crea un archivo vacío con los campos |
| PostgreSQL, SQL Server, MySQL | Servidor | No: Claude Code escribe la conexión |

Una tabla es una línea: `Name: Field type, Field type`. Los tipos son integer, real, text, boolean y date.

En el texto de una tabla, estas palabras pueden seguir al tipo de un campo: `key` (clave), `required` (obligatorio), `unique` (único), `default` con un valor, y `references` con otra tabla y su campo:

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

El editor de las tablas está en el centro de la página:

| Botón | Qué hace |
| --- | --- |
| STRUCTURE | Las tablas y sus campos. |
| CONTENT | Las filas del archivo: leer, añadir, cambiar, eliminar. |
| SQL | Los comandos que crean las tablas, y los suyos propios. |
| READ THE FILE | Trae las tablas del archivo al diseño. |
| UPDATE THE FILE | Adapta la base de datos al diseño. Sus filas se conservan, y antes se hace una copia. |
| WIDE VIEW | Oculta o muestra los paneles junto al editor. |

Un proyecto puede tener varias bases de datos: haga clic en **NEW DATABASE**. Un campo puede apuntar a una tabla de otra base, y una línea que empieza por `index` acelera la búsqueda por esos campos:

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

La propia base de datos garantiza un enlace dentro de un archivo. En un enlace entre dos bases, lo comprueba el programa. **VIEWER** dibuja todas las bases, sus tablas, sus índices y sus enlaces. **CREATE ITS SCREENS** crea la lista, el formulario y las funciones de las tablas que aún no los tienen.

![VIEWER](../images/viewer.png)

*VIEWER: las tablas de las bases de datos y los enlaces entre ellas.*

## 8. MODELS

![MODELS](../images/models.png)

*MODELS: los cinco pasos del asistente.*

| Escenario | Resultado | Necesita |
| --- | --- | --- |
| Text generation<br>Generación de texto | Un modelo pequeño que escribe con el estilo de sus textos | Archivos de texto |
| Text classification<br>Clasificación de texto | Un modelo que ordena textos en categorías | Un archivo CSV con un texto y una etiqueta |
| Ollama model<br>Modelo de Ollama | El cliente de un modelo grande, que también puede leer imágenes | Ollama, donde funciona el programa |
| Questions and answers (preguntas y respuestas) | Un modelo que encuentra la respuesta más cercana en su archivo | Un archivo CSV con una pregunta y una respuesta |
| Number prediction (predicción de un número) | Un modelo que estima un número, como un precio | Un archivo CSV con columnas de valores |
| Text groups (grupos de textos) | Un modelo que reúne los textos parecidos | Textos, sin etiqueta |
| Combined model (modelo combinado) | Un solo modelo hecho de varios otros | Al menos un modelo del proyecto |

| Tamaño de un generador | Valores | Tiempo |
| --- | --- | --- |
| Small (pequeño) | Unos 100.000 | Rápido de probar |
| Medium (mediano) | Unos 360.000 | 10 minutos o más |
| Large (grande) | Unos 1,3 millones | Una hora o más |

El entrenamiento se hace en su ordenador. Muestra el error con textos reservados, y STOP conserva el mejor resultado. El modelo se convierte en una clase C# sin ningún paquete.

Un generador de texto imita: no conoce hechos ni responde preguntas. Para eso, elija **Questions and answers**, un micromodelo o un modelo grande. MCPSoftMaker no crea modelos multimodales: usa los de Ollama.

- **Micro models**: una lista ofrece 24 modelos pequeños de Microsoft, Google, Meta, IBM y otros, que un ordenador corriente ejecuta con Ollama. **OPEN ITS PAGE** y **OPEN IT IN OLLAMA** abren sus enlaces. Un papel y algunos ejemplos lo convierten en especialista.
- **TRAIN AGAIN OR CHANGE**: un modelo aprende datos nuevos y conserva lo que sabe. El resultado compara las dos versiones con los mismos datos.
- **CARD**: cada modelo tiene sus etiquetas, sus versiones, su calidad medida y su modo de empleo.
- **PLUG IT IN A SCREEN** y **TOOL OF THE AGENTS**: el modelo se convierte en un plug con su propia pantalla, o en una herramienta que llaman los agentes del programa.
- **Combined model**: ponga los modelos en una zona de dibujo y enlace sus cajas. La respuesta de uno va al siguiente, una palabra en un enlace elige el camino, y **VOTE** conserva la respuesta más frecuente. El resultado es un solo modelo.

![MODELS](../images/combine.png)

*MODELS: varios modelos combinados en uno solo.*

## 9. AGENTS

![AGENTS](../images/agents.png)

*AGENTS: un agente recursivo y sus límites.*

Un agente recibe una tarea, elige sus herramientas y trabaja durante varios turnos. Un agente **recursivo** también da partes de su trabajo a otros agentes. MCPSoftMaker escribe su código C# y, si usted quiere, su pantalla.

| Parámetro | Función | Valores |
| --- | --- | --- |
| Model runs with, Model, Effort<br>Servicio del modelo, modelo, esfuerzo | Claude, facturado por cada uso, u Ollama, en su ordenador |  |
| Instructions<br>Instrucciones | Qué hace, y cómo | Texto |
| Read, Write files<br>Leer, escribir archivos | Acceso a una sola carpeta de trabajo. Una persona aprueba cada archivo escrito |  |
| Its own tools<br>Sus propias herramientas | Una en cada línea: `name(parameter:type): description`. "!" antes de los dos puntos pide una aprobación. Claude Code escribe su código | string, int, number, bool |
| Levels<br>Niveles | Profundidad de la recursión | 1 a 5 |
| Agents in all<br>Agentes en total | Para un agente recursivo | 2 a 100 |
| Turns<br>Turnos | Para cada agente | 1 a 200 |
| Tokens for the whole task<br>Tokens para toda la tarea | Limita el coste | 1.000 a 100.000.000 |
| Tokens for one answer<br>Tokens para una respuesta |  | 256 a 32.000 |
| Minutes<br>Minutos |  | 1 a 240 |
| Questions at the same time<br>Preguntas al mismo tiempo |  | 1 a 16 |

El agente se detiene en el primer límite que alcanza. Funciona en un terminal, desde C# o a través del servidor REST, donde las herramientas que necesitan aprobación se rechazan porque nadie puede responder.

Un agente Claude necesita `ANTHROPIC_API_KEY`. No se usa la suscripción de Claude Code.

## 10. CLAUDE TOOLS

![CLAUDE TOOLS](../images/claude-tools.png)

*CLAUDE TOOLS.*

Estas herramientas ayudan a Claude Code mientras escribe el programa. Los agentes del capítulo anterior trabajan dentro del programa.

| Herramienta | Función | Archivo |
| --- | --- | --- |
| Skill | Un método que Claude sigue cuando es útil, o con /name | `.claude/skills` |
| Subagente | Un asistente aparte, con sus propias instrucciones y herramientas | `.claude/agents` |
| Hook | Un comando que se ejecuta solo en un momento elegido | `.claude/settings.json` |
| Servidor MCP | Nuevas herramientas para Claude: un servidor nuevo en C#, un programa o un servidor remoto | `.mcp.json` |

Un hook se ejecuta sin preguntar: añada solo comandos que entienda. Escriba un secreto como `${NAME}`, para que se lea de una variable de entorno.

## 11. CODE AGENT

![CODE AGENT](../images/claude-code.png)

*CODE AGENT.*

| Botón | Qué hace |
| --- | --- |
| GENERATE | Ejecuta Claude Code en la carpeta del proyecto, con el diseño y su petición |
| STOP | Lo termina. Los archivos ya escritos se conservan |
| WHOLE DESIGN | Prepara una petición para todo el programa |
| LEAVE FOR THE AGENT | Guarda la petición para una sesión, que la toma con `/softmaker work` |
| Peticiones anteriores | El historial, con cada resultado |

La conversación continúa de una petición a la siguiente. Claude Code puede modificar los archivos y ejecutar solo estos comandos:

| Lenguaje | Comandos |
| --- | --- |
| C# | `dotnet build`, `test`, `restore`, `add` |
| Python | `python -m pytest`, `pip install`, `py_compile`; para Django, `makemigrations`, `migrate` y `check` |
| TypeScript, JavaScript | `npm install`, `npm run build`, `npm test` |
| Java | `mvn test`, `compile`, `package` |
| Rust | `cargo build`, `check`, `test`, `clippy`, `fmt`, `add` |

MCPSoftMaker encuentra Claude Code en el PATH, en su carpeta habitual o en la extensión de Visual Studio Code o Cursor. Defina `MCPSOFTMAKER_CLAUDE` para usar otro.

### Elegir el agente

La lista **Agent that writes the code** (Agente que escribe el código), a la izquierda de cada página, elige el agente. Puede cambiarlo en cualquier momento: el diseño y el código se quedan, y el agente siguiente continúa a partir de ellos.

Cada agente es un programa de su fabricante, con su propia cuenta, precio y límites. Si no está instalado, la página CODE AGENT muestra cómo instalarlo:

| Agente | Fabricante | Instalación |
| --- | --- | --- |
| [Claude Code](https://claude.com/product/claude-code) | Anthropic | Windows: `irm https://claude.ai/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://claude.ai/install.sh \| bash` |
| [Codex (ChatGPT)](https://developers.openai.com/codex/cli) | OpenAI | `npm install -g @openai/codex` |
| [Mistral Vibe](https://docs.mistral.ai/mistral-vibe/introduction) | Mistral AI | `uv tool install mistral-vibe` |
| [GitHub Copilot](https://github.com/features/copilot/cli) | GitHub | `npm install -g @github/copilot` |
| [Cursor](https://cursor.com/cli) | Anysphere | Windows: `irm 'https://cursor.com/install?win32=true' \| iex`; Linux, macOS: `curl https://cursor.com/install -fsS \| bash` |
| [Antigravity (Gemini)](https://antigravity.google) | Google | Linux, macOS: `curl -fsSL https://antigravity.google/cli/install.sh \| bash`; Windows: Véase su sitio web |
| [Gemini CLI](https://github.com/google-gemini/gemini-cli) | Google | `npm install -g @google/gemini-cli` |
| [Qwen Code](https://github.com/QwenLM/qwen-code) | Alibaba | `npm install -g @qwen-code/qwen-code` |
| [Grok Build](https://x.ai/cli) | xAI | Windows: `irm https://x.ai/cli/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://x.ai/cli/install.sh \| bash` |
| [OpenCode](https://opencode.ai) | Anomaly | `npm install -g opencode-ai` |
| [Aider](https://aider.chat) | Aider | `python -m pip install aider-install; aider-install` |
| [Goose](https://goose-docs.ai) | Agentic AI Foundation | Linux, macOS: `curl -fsSL https://github.com/aaif-goose/goose/releases/download/stable/download_cli.sh \| bash`; Windows: Véase su sitio web |
| [Cline](https://cline.bot) | Cline | `npm install -g cline` |
| [Kilo Code](https://kilo.ai) | Kilo | `npm install -g @kilocode/cli` |
| [Kimi Code](https://www.kimi.com/code) | Moonshot AI | Véase su sitio web |
| [Factory Droid](https://factory.ai) | Factory | `npm install -g droid` |
| [Crush](https://github.com/charmbracelet/crush) | Charm | `npm install -g @charmland/crush` |
| [Kiro](https://kiro.dev/cli) | Amazon | Linux, macOS: `curl -fsSL https://cli.kiro.dev/install \| bash`; Windows: Véase su sitio web |
| [Auggie](https://www.augmentcode.com) | Augment Code | `npm install -g @augmentcode/auggie` |
| [Continue](https://www.continue.dev) | Continue | `npm install -g @continuedev/cli` |
| [OpenHands](https://openhands.dev) | OpenHands | `uv tool install openhands` |
| [Junie](https://www.jetbrains.com/junie) | JetBrains | Linux, macOS: `curl -fsSL https://junie.jetbrains.com/install.sh \| bash`; Windows: Véase su sitio web |

**Another agent** (Otro agente) inicia su propio comando: `{file}` se sustituye por el archivo de la petición, y `{prompt}` por una frase que remite a él.

ChatGPT, Le Chat, Claude, Gemini, Copilot, DeepSeek, Grok, Perplexity, Qwen y Kimi también se pueden usar como páginas web. No pueden leer su carpeta: MCPSoftMaker copia la petición y el diseño, usted los pega en la página y después pone los archivos de la respuesta en la carpeta del código fuente.

Algunos agentes solo pueden trabajar si tienen permiso para ejecutar cualquier comando sin preguntar. MCPSoftMaker no los inicia hasta que usted marca la casilla que lo permite. Hágalo solo en un proyecto que pueda recuperar con Git.

Solo Claude Code se ha probado con MCPSoftMaker. Los demás agentes se inician como indicaba la documentación de sus fabricantes en diciembre de 2026, y pueden cambiar.

Un agente que acepta servidores MCP también puede usar las herramientas de MCPSoftMaker: dele el comando `MCPSoftMaker --mcp`, con la ruta completa del programa.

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

## 12. RUN

![RUN](../images/run.png)

*RUN: la salida de las pruebas, y FINALIZE.*

### Qué ocurre cuando hace clic en RUN

1. Python: se crea el entorno `.venv` en el proyecto y se instala `requirements.txt`. Node.js: se ejecuta `npm install`. Ambos se repiten solo cuando cambia la lista de paquetes.
2. Django: se aplica `migrate`.
3. Se inicia el comando del README. Su salida aparece línea a línea; se conservan los últimos 200.000 caracteres.
4. Cuando un programa web escribe su dirección, aparece **OPEN IN BROWSER**. Solo se acepta una dirección de este ordenador.
5. **STOP** termina el programa y todo lo que inició.

Los comandos están en el apéndice A. `<Name>.Api` se puede iniciar de la misma manera cuando el proyecto tiene un servidor REST.

### Qué hace FINALIZE

1. Ejecuta las pruebas. Un fallo lo detiene todo.
2. Un programa C# o Rust se compila en Release en la carpeta `apps` de los datos (capítulo 19), aparte del proyecto: puede seguir cambiando el código mientras usa la versión terminada. Los archivos que la versión anterior escribió en su carpeta se copian en la nueva.
3. Un programa Python, Node.js, Java o .NET MAUI conserva sus comandos y se inicia desde su proyecto.
4. Se registran la versión, las notas y la fecha.

Si la compilación falla, la versión anterior queda como estaba. .NET MAUI para teléfonos, Expo y Android views no se pueden finalizar.

### El mismo programa en otro lenguaje

La primera lista de **RUN** contiene todos los frameworks que hacen el mismo tipo de programa, el del proyecto primero. Para una ventana C#, elija por ejemplo **Python - Tkinter** y haga clic en **RUN**: el programa se escribe, se compila y se inicia en `versions/<framework>`. El diseño y los datos son los mismos, y el primer programa no cambia.

![RUN](../images/run-language.png)

*RUN: el mismo diseño, listo para iniciarse en Python.*

MCPSoftMaker escribe todo el programa en C# y en Python, con los frameworks citados en el capítulo 11. Para los demás escribe los primeros archivos, y **WRITE WITH AI** prepara la petición. **FINALIZE** actúa solo sobre el lenguaje del proyecto.

### Dar el programa a otras personas: PACKAGE

**PACKAGE**, a la derecha de **STOP**, crea instaladores. Tienen las mismas páginas que el instalador de MCPSoftMaker, en once idiomas: instalar, reparar y desinstalar.

![PACKAGE](../images/package.png)

*PACKAGE: los sistemas, los textos del instalador y la firma.*

1. Elija **WINDOWS**, **LINUX**, **MACOS** o los tres a la vez.
2. Compruebe el nombre, la versión, el editor, el aviso que aceptar y el icono.
3. Elija una firma si tiene un certificado y haga clic en **CREATE**. Las pruebas no se ejecutan, salvo si marca **Run the tests of the program first**. No aparece ninguna ventana de consola durante la instalación ni al iniciar el programa.

| Programa | Sistemas | Lo que necesita su usuario |
| --- | --- | --- |
| C# | Windows, Linux, macOS (WPF y Windows Forms: solo Windows) | Nada |
| Python | Windows, Linux, macOS | Python 3.10 o posterior, e Internet en el primer inicio para sus paquetes |
| Rust | El sistema de su equipo | Nada |
| Otros lenguajes, teléfonos | Ninguno | Elija C# o Python en RUN: el diseño es el mismo |

Los instaladores y su `SHA256SUMS` están en `dist/installers` del proyecto, o en la carpeta que elija. Sus datos, sus archivos `.env` y las pruebas no se incluyen. Un programa instalado guarda sus datos en la carpeta de su usuario, y desinstalarlo no los borra. Para crear un instalador hace falta el SDK de .NET, también para un programa Python.

**Firma.** En Windows, un certificado del equipo (también el de una tarjeta o de un servicio en línea como SimplySign) o un archivo PFX firma el programa y su instalador, con un sello de tiempo. La contraseña nunca se guarda. Para Linux, GnuPG escribe una firma junto al instalador. Para macOS, la firma solo se hace en un Mac.

## 13. PROJECTS

![PROJECTS](../images/projects.png)

*PROJECTS.*

### Duplicar y cambiar el nombre

Una copia tiene su propia carpeta, su propio historial de Git y ninguna dirección de GitHub. Los nombres en su código fuente no cambian: MCPSoftMaker los recuerda, y sus comandos los siguen usando. Cambiar el nombre funciona igual, y no mueve la carpeta.

### Exportar

Un archivo `.softmaker` es un archivo ZIP:

| Contenido | Función |
| --- | --- |
| `project.json` | El diseño: pantallas, plugs, enlaces, funciones, datos, modelos y agentes. Los objetos se refieren unos a otros por su nombre |
| `files/` | Los archivos fuente, salvo que haya exportado solo el diseño |

Estos archivos quedan fuera:

- los que Git ignora: compilaciones, paquetes, bases de datos locales;
- los archivos `.env`, excepto `.env.example`; `secrets.json`; claves y certificados (`.pfx`, `.p12`, `.key`, `.pem`, `.jks`, `.keystore`). MCPSoftMaker los enumera;
- los enlaces simbólicos, que podrían traer un archivo de otro lugar.

Un secreto escrito dentro de un archivo fuente no se puede reconocer: revise su código antes de compartirlo.

### Importar

Un paquete puede venir de cualquiera, así que todo se comprueba antes de escribir nada:

- el formato, el framework y cada tipo de pantalla, plug, paso y datos;
- los enlaces entre los objetos;
- la ruta de cada archivo, que debe quedar dentro del proyecto y fuera de `.git`;
- el número de archivos (50.000) y el tamaño total (2 GB), medidos durante la lectura.

La carpeta debe ser nueva o estar vacía. Una importación fallida no deja nada, ni en la base de datos ni en el disco. Un diseño exportado solo recibe código inicial nuevo. Un modelo entrenado no forma parte de un diseño exportado solo: créelo de nuevo.

MCPSoftMaker no ejecuta por sí mismo un programa importado. Le avisa cuando el proyecto contiene hooks o servidores MCP, que Claude Code iniciaría.

### Importar un programa hecho fuera de MCPSoftMaker

1. En **PROJECTS**, haga clic en **IMPORT A PROGRAM** y elija su carpeta.
2. MCPSoftMaker reconoce el lenguaje y el framework, y dice si el programa es compatible. Compruebe el framework y confirme.
3. El programa se copia en un proyecto nuevo. Su código se lee, nunca se ejecuta, y el diseño se rellena: las pantallas en **DESIGN**, los enlaces en **LINKS**, las funciones en **FUNCTIONS**, las tablas en **DATA** y los modelos en **MODELS**.
4. Compruebe el diseño y cámbielo. **WHOLE DESIGN**, en **CODE AGENT**, lo envía después al agente.

Una parte que no se reconoce se queda en el código: dibújela en **DESIGN**, o pregunte al agente.

### Quitar

REMOVE elimina el proyecto de la base de datos, con sus peticiones y su programa finalizado. La carpeta del proyecto y GitHub no se tocan.

### DELETE

Elimina para siempre el diseño, la carpeta del proyecto y su repositorio en GitHub, después de una confirmación. Nada puede recuperarlos. Para eliminar el repositorio, su sesión de GitHub necesita el derecho `delete_repo`; si no, se abre la página del repositorio.

## 14. EXAMPLES

![EXAMPLES](../images/examples.png)

*EXAMPLES.*

77 ejemplos cubren todos los frameworks y estos campos: primeros pasos, inteligencia artificial, empresa, finanzas, juegos, medios, aplicaciones móviles, ciencia y educación, seguridad, API web y sitios web. 30 son programas completos con sus pruebas; 47 son diseños. La lista completa está en `MCPSoftMaker/Examples/README.md`.

Un ejemplo es una carpeta con el mismo contenido que un proyecto exportado. Para añadir el suyo:

1. Use **EXPORT DESIGN ONLY**, o **EXPORT** para incluir el código.
2. Extraiga el archivo en una carpeta nueva de `MCPSoftMaker/Examples`.
3. Añada `category`, `description` y `guide` en `project.json`.
4. Instale MCPSoftMaker de nuevo.

## 15. APPLICATIONS

![APPLICATIONS](../images/applications.png)

*APPLICATIONS.*

| Tipo de programa | Cómo funciona |
| --- | --- |
| Con una ventana | En su propia ventana. Sigue abierto cuando se cierra MCPSoftMaker |
| Sitio web o API web | Dentro de MCPSoftMaker, que muestra su salida y lo detiene al cerrarse |

Un programa web C# recibe un puerto libre cuando el habitual está ocupado. Cada inicio se cuenta. **NEW VERSION** abre RUN, donde FINALIZE reemplaza la versión. **REMOVE** elimina el programa compilado y los datos que escribió en su propia carpeta; el proyecto se queda.

## 16. El servidor de API REST

Un pequeño programa C# junto al suyo, para cualquier lenguaje y para teléfonos.

| Petición | Respuesta |
| --- | --- |
| `GET /api/status` | El servidor funciona |
| `GET /api/models` | La lista de los modelos |
| `POST /api/models/{name}/classify`, `/generate` o `/chat` | La respuesta de un modelo |
| `POST /api/agents/{name}/run` | El resultado de un agente |

Escucha en `http://127.0.0.1:5080`, solo para este ordenador. Con la variable `API_KEY`, cada petición debe enviarla en el encabezado `X-Api-Key`. Añada un inicio de sesión real y HTTPS antes de publicarlo.

## 17. El servidor MCP

| Instalación | Comando |
| --- | --- |
| Windows (PowerShell) | `claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp` |
| Linux | `claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp` |
| macOS | `claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp` |

| Herramienta | Qué hace |
| --- | --- |
| `open_interface` | Abre la interfaz gráfica de MCPSoftMaker en el ordenador del usuario. |
| `list_projects` | Enumera los proyectos con su carpeta, su tipo y el número de peticiones en espera. |
| `list_applications` | Enumera los programas finalizados que el usuario inicia desde la página APPLICATIONS. |
| `list_examples` | Enumera los ejemplos que import_project puede traer, con su framework y su contenido. |
| `import_project` | Crea un proyecto a partir de un ejemplo de list_examples, o de un archivo .softmaker exportado por MCPSoftMaker. Nunca sobrescribe una carpeta existente. El código de un archivo puede venir de cualquiera: léalo antes de ejecutarlo. |
| `inspect_external_project` | Examina una carpeta de código escrito fuera de MCPSoftMaker y dice si se puede importar. Nunca ejecuta ese código. |
| `import_external_project` | Importa ese programa en un proyecto nuevo y rellena su diseño a partir del código. |
| `export_project` | Escribe un proyecto en un solo archivo .softmaker, para guardarlo o dárselo a alguien. Los archivos ignorados por Git y los que contienen secretos quedan fuera. |
| `duplicate_project` | Copia un proyecto, con su diseño y su código fuente, en una carpeta nueva junto al original. |
| `list_options` | Enumera los lenguajes, los frameworks con sus licencias, los tipos de almacenamiento, los controles y los pasos de función. |
| `get_design` | Devuelve el diseño completo de un proyecto: pantallas, controles, enlaces, datos y funciones. |
| `create_project` | Crea un proyecto en el disco local, con sus primeros archivos y un repositorio Git. Nunca sobrescribe una carpeta existente. |
| `add_screen` | Añade una ventana, una página web o un recurso de API a un diseño. |
| `add_control` | Coloca un control en una pantalla, o un punto de acceso en un recurso de API (kind es el método HTTP y text la ruta). Las posiciones están en píxeles desde la esquina superior izquierda. |
| `link_screens` | Enlaza dos pantallas, opcionalmente a través del control que abre la segunda. |
| `add_data_source` | Añade una base de datos o un archivo a un diseño. No crea el archivo. |
| `add_function` | Añade una función hecha de pasos que se ejecutan uno tras otro. |
| `set_properties` | Ajusta las propiedades de una pantalla, un plug, un enlace, una función, un paso o una fuente de datos. Sin valores, enumera las que puede tener este objeto. |
| `set_colors` | Da un tema de colores a todas las pantallas o a una de ellas, y a sus botones. |
| `create_text_generator` | Entrena un modelo de lenguaje pequeño con los textos del usuario, en este ordenador, y lo añade al proyecto como código C# portable. Tarda el número de minutos dado. Imita un estilo: no conoce hechos ni responde preguntas. |
| `create_text_classifier` | Entrena un modelo que ordena textos en categorías, a partir de un archivo CSV, y lo añade al proyecto como código C# portable. |
| `add_ollama_model` | Añade el cliente C# de un modelo grande existente (LLM o multimodal) ejecutado por Ollama. No descarga el modelo. |
| `train_model` | Entrena con un archivo CSV un modelo de preguntas y respuestas, de predicción de un número o de grupos de textos. |
| `retrain_model` | Vuelve a entrenar un modelo del proyecto con datos nuevos y compara las dos versiones. |
| `list_micro_models` | Lista los micromodelos de Microsoft, Google, Meta, IBM y otros, con su tamaño, licencia y enlaces. |
| `combine_models` | Hace un solo modelo a partir de varios modelos del proyecto. |
| `use_model` | Pone un modelo en una pantalla lista, o entre las herramientas de los agentes. |
| `ask_model` | Pregunta a un modelo del proyecto, para probarlo. |
| `describe_model` | Lee o cambia la ficha de un modelo: etiquetas, versiones, calidad y uso. |
| `create_api_server` | Añade al proyecto un servidor de API REST en C#, con una ruta para cada uno de sus modelos de IA, o actualiza esas rutas. |
| `quick_create` | Crea de una vez las tablas, las pantallas o las rutas, los enlaces y las funciones de un programa, a partir de lo que gestiona. |
| `write_program` | Escribe el código fuente de un programa C# o Python a partir de su diseño, sin ningún modelo, y devuelve lo que queda por completar. |
| `add_ready_screens` | Dibuja pantallas ya preparadas con sus funciones, para cambiarlas después: ciencia, administración, finanzas, edición de vídeo y audio, videojuego. |
| `create_agent` | Añade un agente de IA al programa del usuario, como código C#: uno simple, o uno recursivo que da trabajo a otros agentes. El mismo nombre cambia sus parámetros. |
| `add_skill` | Añade un skill de Claude Code a un proyecto, en .claude/skills. Nunca reemplaza uno existente. |
| `add_subagent` | Añade un subagente de Claude Code a un proyecto, en .claude/agents. Nunca reemplaza uno existente. |
| `add_hook` | Añade un hook a .claude/settings.json: una acción que Claude Code ejecuta por sí mismo ante un evento. Úselo solo cuando el usuario lo haya pedido. |
| `add_mcp_server` | Declara un servidor MCP en .mcp.json: un servidor C# nuevo escrito para el proyecto (indique serverTools), un programa existente (indique command) o un servidor remoto (indique url). |
| `get_next_request` | Toma la petición más antigua que el usuario dejó para Claude Code en la interfaz. Haga el trabajo en la carpeta del proyecto y luego llame a complete_request. |
| `complete_request` | Registra el resultado de una petición tomada con get_next_request. |

En el repositorio GBNEWS, `/softmaker` abre la ventana y `/softmaker work` hace las peticiones en espera.

## 18. Git y GitHub

SYNCHRONIZE registra los cambios, recibe los de GitHub y luego envía los suyos. Un conflicto nunca se fuerza: el intercambio se cancela y el conflicto debe resolverse en un editor. MCPSoftMaker usa el inicio de sesión de Git de su ordenador y nunca ve su contraseña.

## 19. Datos y seguridad

| Elemento | Lugar |
| --- | --- |
| Carpeta de datos en Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Carpeta de datos en Linux y otros Unix | `~/.local/share/MCPSoftMaker` |
| Carpeta de datos en macOS | `~/Library/Application Support/MCPSoftMaker` |
| Base de datos | `softmaker.db`, en la carpeta de datos, o el archivo indicado por `MCPSOFTMAKER_DB` |
| Programas C# y Rust finalizados | `apps`, junto a la base de datos |
| Idioma de la interfaz | `language.txt`, junto a la base de datos |
| Vista de la interfaz | `view.txt`, junto a la base de datos |
| Programa instalado y ejemplos | `%LOCALAPPDATA%\Programs\MCPSoftMaker Demo` en Windows, `~/.local/opt/mcpsoftmaker-demo` en Linux, `~/Applications/MCPSoftMaker Demo.app` en macOS |
| Diseño que lee Claude Code | `.softmaker/DESIGN.md`, en cada proyecto |
| Parámetros de los agentes | `.softmaker/agents`, en el proyecto |
| Herramientas de Claude Code | `.claude` y `.mcp.json`, en el proyecto |

| Tabla | Contenido |
| --- | --- |
| SoftProject | Los proyectos, con su carpeta, su framework y sus opciones |
| SoftApp | Las versiones finalizadas, sus notas y sus inicios |
| Screen, ScreenControl, ScreenLink | Las pantallas, sus plugs y los enlaces |
| SoftFunction, FunctionNode, NodeLink | Las funciones, sus pasos y los enlaces |
| DataSource, AiModel | Los datos, los modelos y los agentes |
| ClaudeRequest | Las peticiones y sus resultados |

- Nada en la base de datos está cifrado: nunca escriba una contraseña en un diseño o una petición. Para proteger los datos de un programa terminado, dé al proyecto la biblioteca de seguridad y cifre los datos usted mismo.
- Los programas se inician sin shell, así que un nombre nunca se lee como un comando.
- La base de datos de una versión anterior se actualiza en el primer inicio.
- MCPSoftMaker no envía nada por sí mismo. Claude Code, GitHub y los gestores de paquetes usan Internet cuando usted los pide.

### Seguridad, cifrado y comunicación

A un proyecto se le puede dar una biblioteca de seguridad propia, **sin paquete externo**, escrita para C# y para Rust. Se copia en el proyecto como `<Name>.Security` (un módulo Rust `security`), y las paletas DESIGN y FUNCTIONS obtienen pasos de seguridad (cifrar, descifrar, calcular una huella, firmar, verificar una firma, intercambiar una clave, derivar una clave de una contraseña, además del servidor TCP, conectar, enviar y recibir).

| Parte | Contenido |
| --- | --- |
| Cifrados | AES-256-GCM y ChaCha20-Poly1305 (autenticados), contraseñas PBKDF2, SHA-2, HMAC; en C# también RSA-OAEP, ECDH y ECDSA |
| Poscuántico | ML-KEM-768 (FIPS 203), escrito desde cero sobre un Keccak propio, con un sobre que lo une a un cifrado rápido. Las versiones C# y Rust coinciden byte a byte |
| Comunicación | Un cliente y un servidor TCP sobre IPv4 e IPv6 a la vez, con un modo seguro opcional: TLS en C#, un canal cifrado con ML-KEM en Rust |

Los cifrados comunes en C# usan la criptografía integrada en la plataforma, que está contrastada; el ML-KEM poscuántico y los hashes son propios, para que un programa no dependa de nada externo. La criptografía propia se ofrece para este producto; audítela antes de un uso de alto riesgo.

Un proyecto C# también puede ser **ofuscado y protegido** al finalizar. La ofuscación oculta las cadenas de texto en claro del programa, sobre una copia para que su propio código fuente nunca se modifique. La anti-manipulación construye una versión Release endurecida sin símbolos, hace que el programa se niegue a ejecutarse bajo un depurador, y lo sella con su propio hash. Un programa administrado no puede guardar un secreto verdadero: esto detiene por tanto la manipulación ocasional y la depuración ordinaria, no a un ingeniero inverso paciente.

### Correo electrónico

La paleta FUNCTIONS tiene un grupo **Email** para que un programa use el correo como cliente, como servidor o ambos. Un cliente abre un buzón y envía con SMTP, lee con IMAP o POP3, compone un mensaje con sus adjuntos y lo entrega. Un servidor escucha los mensajes por SMTP en IPv4 e IPv6 y los toma uno a uno. Para el procesamiento, un mensaje recibido se analiza en sus partes y el correo entrante se filtra por reglas sobre el remitente, el asunto o el contenido. Claude Code los escribe con la biblioteca de correo del proyecto, como MailKit para C#; no se envía nada hasta que el programa se ejecuta, y el diseño solo registra la intención y los nombres, nunca una cuenta ni una contraseña.

### Dispositivos: USB, puerto serie y MQTT

Los plugs **IoT** conectan un programa con una placa o un instrumento: Arduino, ESP32, receptor GPS, balanza. **SerialConnection** elige el puerto y su velocidad, y **SerialMonitor** muestra las líneas que llegan: cada una puede iniciar una función. **SensorGauge** muestra un valor, **DeviceSwitch** envía una orden y **DeviceTable** enumera los objetos.

- **Read sensor value** toma un número por su nombre: `temp` en la línea `temp=21.5;hum=48`.
- El puerto **Simulator** es un dispositivo que no existe. Envía una temperatura, una humedad, una luz y una posición GPS, para probar el programa sin el hardware.
- **Send over MQTT** y **Read from MQTT** hablan con los objetos conectados a través de un servidor: `mqtt://` o, cifrado, `mqtts://`. La contraseña se queda en una variable de entorno.
- Un teléfono no da un puerto serie a sus aplicaciones: use allí MQTT. MCPSoftMaker escribe estas partes en C# y Python; en otro lenguaje, las escribe el agente.

![SensorStation](../images/devices.png)

*DESIGN: SensorStation.*

### Mapas y posiciones GPS

**MapView** muestra los puntos de una tabla en un mapa que el usuario mueve y amplía. Indíquele los campos de la latitud, la longitud y el nombre. **GpsInput** comprueba una posición escrita, **Read GPS position** lee un receptor, **Distance between points** da los kilómetros y **Show on map** marca un lugar.

- El fondo viene de OpenStreetMap y necesita Internet. **Address of another background** acepta la dirección de otro servidor de mapas, con `{z}`, `{x}` e `{y}`. Con **None** se dibujan solo los puntos.
- Mantenga la mención «© OpenStreetMap contributors» en el mapa y lea las condiciones de uso de su servidor antes de dar su programa a muchas personas.

## 20. Estructura del código fuente

| Carpeta | Contenido |
| --- | --- |
| `src/MCPSoftMaker.Core` | La base de datos, el diseño, la escritura de los proyectos, los paquetes, RUN, las aplicaciones, los modelos, los agentes, Git y Claude Code |
| `src/MCPSoftMaker` | La ventana (Avalonia) y el servidor MCP |
| `src/MCPSoftMaker/Languages` | Las traducciones de la interfaz: un archivo por idioma, donde el texto en inglés es la clave |
| `Examples` | Los ejemplos |
| `tests/MCPSoftMaker.Tests` | Las pruebas |
| `Documents` | Los documentos en once idiomas, sus imágenes y `build.py`, que escribe los archivos PDF |

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

Para las pruebas rápidas solamente, añada `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`.

## 21. Límites

- El diseño se lee del código cuando se importa un programa. Los cambios hechos después en el código no aparecen en la interfaz.
- Un repositorio de GitHub debe crearse primero en GitHub.
- Los programas que MCPSoftMaker escribe por sí mismo se han construido y probado con los frameworks de C# citados en el capítulo 11. La versión móvil solo se ha probado en un ordenador.
- GitHub Actions compila, instala y prueba MCPSoftMaker en Windows, Linux (Ubuntu) y macOS. En macOS se ejecutan todas las pruebas salvo la que comprueba que la disposición es la misma en todos los idiomas, que depende de la medición del texto del sistema. En Linux y macOS, nadie ha usado todavía su ventana a mano. Otro sistema Unix, como FreeBSD, necesita una versión de .NET 11 para él, y no se ha probado.
- En Linux y macOS, **STOP** cierra enseguida un programa finalizado que tiene una ventana, sin preguntar si se guarda.
- Los 30 ejemplos completos se han compilado, y sus pruebas pasan. Los 47 diseños se han importado; los programas que Claude Code escribe a partir de ellos no se han probado.
- RUN y FINALIZE se han probado con proyectos C#, Python y Rust. Los comandos para Node.js y Java son los de su README, pero no se han probado desde RUN.
- La ventana de Kivy y el proyecto Android Java no se han ejecutado. No se ha instalado ninguna aplicación en un teléfono. .NET MAUI para ordenador se ha iniciado en Windows, no en un Mac.
- Los Dockerfiles y los flujos de GitHub Actions no se han ejecutado.
- Los agentes se han probado con servidores Claude y Ollama simulados.
- La interfaz y los documentos en inglés son la referencia: las traducciones las escribió Claude y no las han revisado hablantes nativos.
- Los programas Python que escribe MCPSoftMaker se han probado en Windows, con Python 3.13.
- El puerto serie se ha probado con un dispositivo simulado, y MQTT con un servidor de prueba: no se ha conectado ninguna placa real ni ningún receptor GPS.
- Los instaladores de PACKAGE se han creado en Windows para los tres sistemas. Los de Windows se han probado: instalar y desinstalar. Los de Linux y macOS no se han iniciado, los de programas Rust no se han creado, y la firma de Apple no se ha probado.
- Solo Claude Code se ha probado con MCPSoftMaker. Los demás agentes se inician como indicaba la documentación de sus fabricantes en diciembre de 2026, y pueden cambiar.
- Revise y pruebe siempre el código generado antes de publicarlo.

## Apéndice A. Los frameworks y sus comandos

| Id | Framework | Lenguaje | Tipo | Licencia | Comando |
| --- | --- | --- | --- | --- | --- |
| `avalonia` | Avalonia | C# | GUI application | MIT | `dotnet run --project src/App` |
| `wpf` | WPF (Windows only) | C# | GUI application | MIT | `dotnet run --project src/App` |
| `winforms` | Windows Forms (Windows only) | C# | GUI application | MIT | `dotnet run --project src/App` |
| `maui-desktop` | .NET MAUI: Windows and Mac | C# | GUI application | MIT | `dotnet run --project src/App` |
| `razor` | ASP.NET Core Razor Pages | C# | Web server | MIT | `dotnet run --project src/App` |
| `mvc` | ASP.NET Core MVC | C# | Web server | MIT | `dotnet run --project src/App` |
| `blazor` | Blazor Server | C# | Web server | MIT | `dotnet run --project src/App` |
| `minimalapi` | ASP.NET Core Minimal API | C# | API web | MIT | `dotnet run --project src/App` |
| `controllers` | ASP.NET Core Controllers | C# | API web | MIT | `dotnet run --project src/App` |
| `tkinter` | Tkinter | Python | GUI application | PSF | `python -m app.main` |
| `pyside6` | PySide6 (Qt) | Python | GUI application | LGPL-3.0 | `python -m app.main` |
| `flask` | Flask with Jinja2 pages | Python | Web server | BSD-3-Clause | `python -m app.main` |
| `django` | Django | Python | Web server | BSD-3-Clause | `python manage.py runserver` |
| `fastapi-jinja2` | FastAPI with Jinja2 pages | Python | Web server | MIT / BSD-3-Clause | `python -m uvicorn app.main:app --reload` |
| `fastapi` | FastAPI | Python | API web | MIT | `python -m uvicorn app.main:app --reload` |
| `electron` | Electron | TypeScript | GUI application | MIT | `npm start` |
| `express-ejs` | Express with EJS pages | TypeScript | Web server | MIT / Apache-2.0 | `npm start` |
| `react` | React (TSX, TypeScript) | TypeScript | Web server | MIT | `npm start` |
| `react-jsx` | React (JSX, JavaScript) | TypeScript | Web server | MIT | `npm start` |
| `express` | Express | TypeScript | API web | MIT | `npm start` |
| `swing` | Swing | Java | GUI application | GPL-2.0 with Classpath Exception | `mvn compile exec:java` |
| `spring-thymeleaf` | Spring Boot with Thymeleaf pages | Java | Web server | Apache-2.0 | `mvn spring-boot:run` |
| `spring-api` | Spring Boot REST | Java | API web | Apache-2.0 | `mvn spring-boot:run` |
| `egui` | egui (eframe) | Rust | GUI application | MIT / Apache-2.0 | `cargo run` |
| `axum-askama` | Axum con páginas Askama | Rust | Web server | MIT / Apache-2.0 | `cargo run` |
| `axum` | Axum | Rust | API web | MIT | `cargo run` |
| `avalonia-mobile` | Avalonia: Android, iPhone and computer | C# | Mobile application | MIT | `dotnet run --project src/App.Desktop` |
| `maui` | .NET MAUI: Android and iPhone | C# | Mobile application | MIT | `dotnet build src/App -t:Run -f net11.0-android` |
| `pwa` | Blazor WebAssembly: web application that the phone installs | C# | Mobile application | MIT | `dotnet run --project src/App` |
| `kivy` | Kivy: Android, iPhone and computer | Python | Mobile application | MIT | `python -m app.main` |
| `expo` | React Native with Expo: Android and iPhone | TypeScript | Mobile application | MIT | `npm start` |
| `android-java` | Android views | Java | Mobile application | Apache-2.0 | `gradle installDebug` |
| `dioxus` | Dioxus: Android, iPhone y ordenador | Rust | Mobile application | MIT / Apache-2.0 | `cargo run` |

`App` es el nombre del proyecto. Los paquetes de un proyecto Python o Node.js se instalan primero: RUN lo hace solo.

## Apéndice B. Plugs

### De una pantalla o una página

| Campo | Plugs |
| --- | --- |
| Display | **Label**, **ProgressBar**, **Image**, **TextViewer**, **Heading** (Título de una página o de una de sus partes), **Badge** (Palabra corta que muestra un estado), **Avatar** (Imagen pequeña de una persona o empresa), **Note** (Consejo o explicación que solo se lee) |
| Action | **Button**, **FileDialog**, **AddButton** (Inicia la función que añade algo), **SaveButton** (Inicia la función que guarda el formulario), **DeleteButton** (Inicia la función que quita la fila elegida), **SearchButton** (Inicia la función que encuentra filas), **RefreshButton** (Lee los datos de nuevo), **PrintButton** (Inicia la función que imprime), **ExportButton** (Inicia la función que escribe un archivo) |
| Input | **TextBox**, **PasswordBox**, **TextArea**, **CheckBox**, **RadioButton**, **ComboBox**, **DatePicker**, **Slider** |
| Data | **ListBox**, **DataGrid**, **TreeView**, **Chart**, **FileViewer**, **SummaryTable** (Tabla corta con los totales), **RecentList** (Las últimas filas de una tabla), **FavoriteList** (Las filas que el usuario ha elegido guardar) |
| Structure | **Panel**, **Tabs**, **Menu**, **StatusBar**, **CardPanel** (Marco alrededor de cosas relacionadas), **GroupBox** (Campos del mismo tema, con su título), **Sidebar** (Zona al lado de la pantalla), **Header** (Zona en lo alto de la pantalla), **Toolbar** (Zona de los botones más usados), **DetailPane** (Zona que muestra la fila elegida) |
| Service | **Scheduler**, **WebRequest**, **ServiceSwitch** (Activa o detiene un servicio del programa), **ConnectionState** (Dice si el servicio responde), **ServerAddress** (Dirección del servicio, escrita por el usuario), **SyncButton** (Pide al servicio los últimos datos), **ServiceLog** (Lo que el servicio ha respondido), **ServiceTable** (Servicios que usa el programa, de una tabla) |
| AI | **AiModel**, **AiChat**, **PromptBox** (Pregunta u orden para la IA), **AnswerBox** (Respuesta de la IA), **AskButton** (Envía la pregunta a la IA), **ModelPicker** (Modelo que responde), **AnswerHistory** (Preguntas y respuestas anteriores), **CreativitySlider** (Libertad que tienen las respuestas) |
| Finance | **PortfolioTable** (Posiciones con su coste, valor y ganancia), **BudgetTable** (Presupuesto de cada mes, con la diferencia), **LedgerTable** (Asientos contables: el debe siempre es igual al haber), **LoanCalculator** (Pagos de un préstamo y su calendario), **CurrencyConverter** (Importe convertido al tipo de cambio de una fecha dada), **AmountInput** (Importe de dinero, comprobado al escribir), **TransactionTable** (Pagos recibidos y hechos), **ExpenseTable** (Gastos con su fecha y su tipo) |
| Science | **FunctionPlot** (Curvas de una o más funciones, con zoom y el valor bajo el puntero), **ScatterPlot** (Puntos medidos, con barras de error y una curva ajustada), **Histogram** (Distribución de una serie, con el número de clases), **Heatmap** (Tabla de valores mostrados como colores, con una escala), **SurfacePlot** (Superficie en tres dimensiones que gira con el puntero), **SpectrumPlot** (Amplitud para cada frecuencia de una señal), **FormulaEditor** (Fórmula escrita por el usuario, comprobada mientras escribe. Se analiza, nunca se ejecuta como código), **MatrixGrid** (Matriz que rellena el usuario), **UnitConverter** (Valor con su unidad, convertido con exactitud), **StatisticsPanel** (Resumen de una serie: cantidad, media, mediana, desviación, cuartiles), **SimulationView** (Dibujo de un modelo que cambia con el tiempo: inicio, pausa, paso y velocidad), **SensorInput** (Medidas leídas de un instrumento, con su hora y su unidad), **MoleculeViewer** (Molécula en tres dimensiones, leída de un archivo MOL o PDB) |
| Administration | **LoginForm** (Nombre y contraseña, con los errores y el inicio de sesión en curso), **UserTable** (Usuarios del programa: buscar, añadir, desactivar), **RoleMatrix** (Permisos de cada rol), **AuditLog** (Quién hizo qué y cuándo. Solo se lee, nunca se cambia), **CalendarView** (Calendario con eventos: día, semana o mes), **ApprovalList** (Peticiones para aprobar o rechazar, con un comentario), **DocumentList** (Documentos con sus versiones y búsqueda), **InvoiceEditor** (Factura o presupuesto: líneas, impuestos y total), **EmployeeTable** (Empleados y sus fichas), **StockTable** (Existencias con una alerta por debajo del mínimo), **SignatureBox** (Firma dibujada con el puntero o el dedo), **KpiTile** (Una cifra importante con su variación), **PrintPreview** (Páginas tal como se imprimirán o se guardarán en PDF), **SettingsForm** (Ajustes del programa, comprobados antes de guardarse) |
| Video and audio | **VideoPlayer** (Vídeo con reproducción, pausa, fotograma a fotograma y tiempo), **Timeline** (Pistas de vídeo y audio: mover, cortar y recortar los clips, con el cabezal de reproducción), **MediaBin** (Archivos importados con una miniatura y una duración, para arrastrar a la línea de tiempo), **WaveformView** (Forma de un sonido, para elegir una parte), **AudioMixer** (Nivel, balance, silencio y solo para cada pista), **Equalizer** (Nivel de cada banda de frecuencias), **LevelMeter** (Nivel del sonido, con una señal cuando es demasiado alto), **EffectsPanel** (Efectos para el clip elegido y sus ajustes), **TransitionsPanel** (Transiciones entre dos clips), **ColorPanel** (Colores de la imagen, con una vista de antes y después), **SubtitleEditor** (Subtítulos, leídos y guardados como SRT o VTT), **RecorderPanel** (Graba una fuente que el usuario ha elegido y ve), **ExportPanel** (Escribe el resultado, con su progreso y una forma de detenerlo) |
| Games | **GameCanvas** (Zona donde se dibuja el juego, con un paso de tiempo fijo), **SpriteView** (Imagen que se mueve, con sus animaciones y sus límites), **TileMap** (Mapa hecho de casillas, con las que detienen al jugador), **Hud** (Información dibujada sobre el juego), **HealthBar** (Salud o energía de un personaje), **Inventory** (Objetos del jugador: usar, mover, soltar), **Minimap** (Mapa pequeño con el lugar del jugador), **DialogueBox** (Palabras de un personaje y respuestas del jugador), **VirtualJoystick** (Joystick en una pantalla táctil), **GameMenu** (Primer menú y menú de pausa), **LevelSelector** (Niveles, con los que siguen bloqueados), **ScoreBoard** (Mejores puntuaciones) |
| Mathematics | **NumberInput** (Número escrito por el usuario, comprobado al escribir), **ResultBox** (Resultado de un cálculo, solo de lectura), **EquationEditor** (Ecuación escrita por el usuario y mostrada como en un libro), **GeometryCanvas** (Puntos, rectas, círculos y ángulos que el usuario mueve), **VectorGrid** (Vectores que el usuario rellena), **GraphCanvas** (Grafo de puntos y líneas, con el camino más corto), **PercentInput** (Porcentaje, comprobado al escribir), **NumberSeries** (Números de una serie, uno por línea) |
| Physics | **QuantityInput** (Magnitud física: un número con su unidad en la indicación), **CircuitEditor** (Circuito eléctrico: componentes, cables, tensión y corriente), **OscilloscopeView** (Señal en el tiempo, con su periodo y su amplitud), **TrajectoryView** (Recorrido de un cuerpo en movimiento, con su velocidad y sus fuerzas), **OpticsBench** (Rayos de luz a través de lentes y espejos), **InstrumentDial** (Indicador de un instrumento, con sus límites y una alerta), **MeasurementTable** (Valores medidos con su hora), **QuantitySlider** (Magnitud que se cambia con el ratón, entre dos límites) |
| Biology | **SequenceEditor** (Secuencia de ADN, ARN o proteína escrita o pegada por el usuario), **SequenceAlignment** (Secuencias alineadas, con sus diferencias en color), **SpeciesTree** (Árbol de parentesco entre especies o secuencias), **MicroscopeView** (Imagen de microscopio con su escala, para medir y contar las células), **PlateGrid** (Placa de pocillos, con la muestra y el valor de cada uno), **PopulationPlot** (Crecimiento de una o más poblaciones en el tiempo), **SampleTable** (Muestras con su fecha y su origen), **SpeciesPicker** (Especie que se elige en una tabla) |
| Communication | **ConversationList** (Conversaciones del usuario, la última primero), **MessageList** (Mensajes de una conversación, en orden de tiempo), **MessageBox** (Mensaje que escribe el usuario, en varias líneas), **ContactPicker** (Persona que se elige entre los contactos), **CallPanel** (Llamada de voz o vídeo, con su duración), **PresenceLight** (Indica quién está en línea, ocupado o ausente), **SubjectBox** (Asunto del mensaje), **AttachmentList** (Archivos que van con el mensaje) |
| IoT | **SensorGauge** (Nivel de un sensor entre su mínimo y su máximo), **DeviceSwitch** (Enciende o apaga una lámpara, un motor o un relé del dispositivo), **DeviceTable** (Objetos conectados, a partir de una tabla), **SerialConnection** (Elige el puerto serie o USB de un dispositivo y lo conecta: Arduino, ESP32, receptor GPS, instrumento), **SerialMonitor** (Líneas que envía el dispositivo. Cada una puede iniciar una función), **DevicePicker** (Dispositivo que se elige entre los conocidos), **CommandBox** (Orden que se envía al dispositivo), **ThresholdSlider** (Límite a partir del cual empieza una alerta), **BatteryLevel** (Carga que queda en el dispositivo), **AlarmLight** (Dice si se ha pasado un límite) |
| Maps | **MapView** (Mapa con los puntos GPS de una tabla. El usuario lo mueve, lo amplía, elige un punto o marca un lugar), **GpsInput** (Posición GPS escrita por el usuario: latitud y longitud, comprobadas), **PlacePicker** (Lugar que se elige entre los guardados), **PlaceList** (Lugares guardados, de una tabla), **RouteTable** (Etapas de un viaje, con su distancia), **AddressInput** (Dirección postal escrita por el usuario), **DistanceBox** (Distancia en kilómetros), **RadiusSlider** (Hasta dónde buscar alrededor de un lugar) |

### De una aplicación móvil, además

| Campo | Plugs |
| --- | --- |
| Mobile | **AppBar** (Barra superior: volver, título y acciones), **BottomTabs** (Pantallas principales, abajo), **Drawer** (Menú que se desliza desde el lado), **FloatingButton** (Acción principal de la pantalla), **SwipeList** (Lista que se arrastra hacia abajo para actualizar, con acciones al deslizar un elemento), **CameraView** (Cámara. El permiso se pide la primera vez que se usa), **BarcodeScanner** (Lee un código QR o un código de barras), **MotionSensor** (Movimiento y dirección del teléfono), **Notification** (Notificación, también con la aplicación cerrada), **BiometricLogin** (Inicio de sesión con el dedo o la cara, a través del sistema), **ShareButton** (Envía un texto o un archivo a otra aplicación) |

### De una API web

| Campo | Plugs |
| --- | --- |
| Endpoint | **GET**, **POST**, **PUT**, **PATCH**, **DELETE**, **HEAD**, **SEARCH**, **OPTIONS** |

## Apéndice C. Pasos de una función

| Campo | Paso | Qué hace |
| --- | --- | --- |
| General | Event | Inicia la función: un evento de un control, una petición, el inicio del programa |
| General | Read value | Lee un control o un parámetro de la petición |
| General | Set value | Cambia un control o la respuesta |
| General | Open screen | Muestra una pantalla o una página |
| General | Close screen | Cierra una pantalla |
| General | Read data | Lee una base de datos o un archivo |
| General | Write data | Añade o cambia datos |
| General | Delete data | Elimina datos |
| General | Condition | Elige un camino: llame a los enlaces yes y no |
| General | Loop | Repite los pasos siguientes |
| General | Calculate | Calcula un resultado |
| General | Call API | Llama a un servicio web |
| General | Ask model | Envía un texto a un modelo de IA del proyecto |
| General | Run agent | Da una tarea a un agente de IA del proyecto |
| Science | Statistics | Media, desviación, correlación, prueba |
| Science | Solve equation | Encuentra los valores que resuelven una ecuación o un sistema |
| Science | Fit curve | Encuentra la curva más cercana a los puntos medidos |
| Science | Transform signal | Filtro, espectro, suavizado |
| Science | Simulate | Calcula el estado siguiente de un modelo |
| Science | Convert units | Cambia la unidad de un valor |
| Science | Read measurements | Lee un instrumento o un archivo de medidas |
| Science | Compute average | Media de valores: (First + Second) / 2 |
| Administration | Check permission | Se detiene cuando el usuario no tiene el derecho |
| Administration | Approve or refuse | Registra la decisión y quién la tomó |
| Administration | Write audit log | Registra quién hizo qué y cuándo |
| Administration | Create PDF | Escribe un documento para imprimir o enviar |
| Administration | Send email | Envía un mensaje después de que el usuario lo confirme |
| Administration | Schedule task | Ejecuta los pasos siguientes más tarde o con regularidad |
| Administration | Back up data | Copia los datos y comprueba la copia |
| Administration | Create task | Añade una tarea a una tabla, con su fecha |
| Finance | Calculate loan | Pagos y calendario de un préstamo |
| Finance | Convert currency | Usa el tipo de cambio de una fecha dada |
| Finance | Value portfolio | Valor, ganancia y riesgo de las posiciones |
| Finance | Post entry | Registra un asiento contable: debe igual a haber |
| Finance | Compute tax | Impuesto sobre un importe: Amount * Rate / 100 |
| Finance | Compute discount | Precio con descuento: Price * (1 - Discount / 100) |
| Finance | Record payment | Añade un pago a una tabla |
| Finance | Find invoices | Encuentra las facturas que cumplen una condición |
| Video and audio | Import media | Lee un vídeo, un sonido o una imagen, y sus propiedades |
| Video and audio | Cut clip | Conserva una parte de un clip, sin cambiar el archivo original |
| Video and audio | Join clips | Pone clips uno tras otro, con una transición |
| Video and audio | Apply effect | Cambia la imagen o el sonido de un clip |
| Video and audio | Mix audio | Combina sonidos con sus niveles |
| Video and audio | Add subtitles | Añade textos con sus tiempos |
| Video and audio | Export media | Escribe el archivo final, con su progreso |
| Video and audio | Add to playlist | Añade un archivo a la tabla de la lista |
| Games | Game loop | Repite los pasos siguientes en cada paso de tiempo |
| Games | Read player input | Teclado, ratón, mando o pantalla táctil |
| Games | Move object | Cambia un lugar a partir de una velocidad |
| Games | Detect collision | Dice qué objetos se tocan |
| Games | Create object | Añade un enemigo, un disparo o un objeto |
| Games | Change score | Puntos, vidas, nivel |
| Games | Play sound | Música o efecto |
| Games | Save game | Guarda el progreso del jugador |
| Mobile | Take picture | Cámara o galería del teléfono |
| Mobile | Read position | Lugar del teléfono, si el usuario lo permite |
| Mobile | Send notification | Mensaje en el teléfono, ahora o más tarde |
| Mobile | Vibrate | Señal corta en la mano |
| Mobile | Share | Da un texto o un archivo a otra aplicación |
| Mobile | Load from server | Lee los últimos datos de un servicio web |
| Mobile | Save on the phone | Guarda los valores, también sin red |
| Mobile | Show alert | Informa al usuario sobre la pantalla |
| Security | Encrypt data | Cifra un texto o bytes, con un cifrado clásico o poscuántico |
| Security | Decrypt data | Vuelve a leer datos que fueron cifrados |
| Security | Hash data | Calcula una huella de los datos con SHA-2 |
| Security | Sign data | Firma los datos con una clave privada |
| Security | Check signature | Verifica una firma frente a una clave pública |
| Security | Exchange key | Acuerda una clave compartida con la otra parte |
| Security | Key from password | Deriva una clave de una contraseña con PBKDF2 |
| Security | Start TCP server | Escucha conexiones sobre IPv4 e IPv6, con un modo seguro opcional |
| Security | Connect over TCP | Abre una conexión a un servidor, con un modo seguro opcional |
| Security | Send over TCP | Envía un mensaje por una conexión |
| Security | Receive over TCP | Lee el siguiente mensaje de una conexión |
| Email | Open mailbox | Se conecta a un buzón como cliente con SMTP, IMAP o POP3 |
| Email | Fetch email | Lee los mensajes del buzón, con un filtro |
| Email | Compose email | Crea un mensaje con su cuerpo y sus adjuntos |
| Email | Deliver email | Envía un mensaje compuesto a través de la conexión |
| Email | Parse email | Analiza un mensaje recibido en sus partes |
| Email | Filter email | Ordena los mensajes entrantes por reglas |
| Email | Start email server | Recibe mensajes por SMTP en IPv4 e IPv6 |
| Email | Receive email | Toma el siguiente mensaje recibido por el servidor |
| Mathematics | Evaluate formula | Calcula la fórmula que el usuario escribió en el paso anterior |
| Mathematics | Derive or integrate | Pendiente de una función, o área bajo su curva |
| Mathematics | Compute matrices | Producto, inversa y determinante, tras comprobar los tamaños |
| Mathematics | Find shortest way | Camino más corto entre dos puntos de un grafo |
| Mathematics | Draw random numbers | Números sacados entre dos límites, para un ensayo o un juego |
| Mathematics | Compute percentage | Parte de un total: Part / Total * 100 |
| Mathematics | Round number | Menos cifras: round(Price, 2) |
| Mathematics | Compare numbers | El mayor o el menor: max(First, Second) |
| Physics | Compute motion | Posición y velocidad siguientes de un cuerpo según sus fuerzas |
| Physics | Compute circuit | Tensión y corriente en cada parte de un circuito |
| Physics | Trace light | Camino de la luz a través de lentes y espejos |
| Physics | Compute wave | Altura de una onda en cada lugar e instante |
| Physics | Compute force | Masa por aceleración: Mass * 9.81 |
| Physics | Compute energy | Energía de un cuerpo en movimiento: 0.5 * Mass * Speed ^ 2 |
| Physics | Compute pressure | Fuerza sobre una superficie: Force / Area |
| Physics | Convert temperature | De Celsius a Fahrenheit: Celsius * 9 / 5 + 32 |
| Biology | Read sequence | Lee una secuencia de ADN, ARN o proteína, como un archivo FASTA |
| Biology | Align sequences | Halla lo que dos secuencias tienen en común |
| Biology | Translate sequence | Convierte el ADN en ARN y en una proteína |
| Biology | Count cells | Cuenta y mide las células de una imagen |
| Biology | Compute growth | Tamaño siguiente de una población según su crecimiento y su límite |
| Biology | Record observation | Guarda en una tabla lo visto, con su fecha |
| Biology | Find sample | Encuentra las muestras que cumplen una condición |
| Biology | Compute concentration | Cantidad en un volumen: Mass / Volume |
| Communication | Send message | Envía un mensaje a una persona o a un grupo, por una conexión cifrada |
| Communication | Receive messages | Lee los mensajes nuevos de una conversación |
| Communication | Start call | Llama a una persona, cuando el usuario ha permitido el micrófono y la cámara |
| Communication | Send file | Envía un archivo elegido por el usuario, con su progreso |
| Communication | Add contact | Añade una persona a la tabla de contactos |
| Communication | Find contact | Encuentra una persona en la tabla de contactos |
| Communication | Delete message | Quita el mensaje elegido |
| Communication | Invite by email | Abre el programa de correo con una invitación |
| IoT | List serial ports | Nombres de los puertos serie y USB del ordenador, uno por línea |
| IoT | Open serial port | Conecta un dispositivo: Arduino, ESP32, receptor GPS, balanza, instrumento |
| IoT | Close serial port | Desconecta el dispositivo |
| IoT | Send over serial | Envía una línea al dispositivo, por ejemplo LED ON |
| IoT | Read serial line | La línea que ha llegado, o la siguiente |
| IoT | Read sensor value | Toma un número de lo que ha enviado el dispositivo, por ejemplo temp=21.5 |
| IoT | Send over MQTT | Envía un mensaje a objetos conectados por un servidor MQTT |
| IoT | Read from MQTT | Espera el próximo mensaje de un objeto conectado |
| IoT | Record measurement | Guarda en una tabla el valor de un sensor |
| IoT | Read last measurements | Lee los valores guardados |
| IoT | Convert measurement | Valor bruto a una unidad: Raw * 3.3 / 4095 |
| IoT | Call device | Consulta un dispositivo que tiene dirección web |
| IoT | Switch device | Enciende o apaga un dispositivo con un servidor MQTT |
| Maps | Read GPS position | Latitud y longitud de un receptor GPS, de una línea o de una posición escrita |
| Maps | Distance between points | Kilómetros entre dos posiciones GPS, por la superficie de la Tierra |
| Maps | Show on map | Marca una posición en un mapa y la muestra |
| Maps | Save place | Guarda una posición con su nombre en una tabla |
| Maps | Find places | Lee los lugares guardados que cumplen una condición |
| Maps | Delete place | Quita el lugar elegido |
| Maps | Compute travel time | Horas de un viaje: Distance / Speed |
| Maps | Convert distance | De kilómetros a millas: Kilometers * 0.621371 |
| General | Show message | Informa al usuario |
| General | Instruction | Cualquier otro paso, descrito con sus palabras |

## Apéndice D. Componentes opcionales

| Lenguaje | Componente | Licencia |
| --- | --- | --- |
| C# | CommunityToolkit.Mvvm | MIT |
| C# | LiveCharts2 | MIT |
| C# | ML.NET | MIT |
| C# | ONNX Runtime | MIT |
| C# | LLamaSharp | MIT |
| C# | Entity Framework Core | MIT |
| C# | Serilog | Apache-2.0 |
| C# | Bootstrap | MIT |
| C# | MudBlazor | MIT |
| C# | Math.NET Numerics | MIT |
| C# | ScottPlot | MIT |
| C# | ClosedXML (Excel files) | MIT |
| C# | MailKit | MIT |
| C# | Quartz.NET | Apache-2.0 |
| C# | NAudio | MIT |
| C# | FFMpegCore (needs FFmpeg) | MIT, FFmpeg: LGPL or GPL |
| C# | LibVLCSharp | LGPL-2.1 |
| C# | MonoGame | MS-PL |
| C# | Raylib-cs | Zlib |
| C# | SkiaSharp | MIT |
| C# | ZXing.Net (bar codes) | Apache-2.0 |
| C# | System.IO.Ports (serial and USB) | MIT |
| C# | System.Device.Gpio (.NET IoT) | MIT |
| C# | MQTTnet | MIT |
| C# | Mapsui | MIT |
| C# | Leaflet | BSD-2-Clause |
| C# | QuestPDF | **De pago**: comercial, edición comunitaria gratuita con condiciones |
| C# | Telerik UI | **De pago**: comercial |
| C# | DevExpress | **De pago**: comercial |
| C# | Syncfusion | **De pago**: comercial, edición comunitaria gratuita con condiciones |
| Python | SQLAlchemy | MIT |
| Python | Hugging Face Transformers | Apache-2.0 |
| Python | Matplotlib | PSF-based |
| Python | NumPy | BSD-3-Clause |
| Python | SciPy | BSD-3-Clause |
| Python | pandas | BSD-3-Clause |
| Python | SymPy | BSD-3-Clause |
| Python | openpyxl (Excel files) | MIT |
| Python | ReportLab (PDF) | BSD-3-Clause |
| Python | MoviePy (needs FFmpeg) | MIT, FFmpeg: LGPL or GPL |
| Python | pygame | LGPL-2.1 |
| Python | Arcade | MIT |
| Python | Bootstrap | MIT |
| Python | pySerial (serial and USB) | BSD-3-Clause |
| Python | Eclipse Paho MQTT | EPL-2.0 / BSD-3-Clause |
| Python | gpiozero (Raspberry Pi) | BSD-3-Clause |
| Python | Folium | MIT |
| Python | GeoPy | MIT |
| Python | Leaflet | BSD-2-Clause |
| TypeScript | Prisma ORM | Apache-2.0 |
| TypeScript | Bootstrap | MIT |
| TypeScript | Plotly.js | MIT |
| TypeScript | Three.js | MIT |
| TypeScript | Phaser | MIT |
| TypeScript | PDFKit | MIT |
| TypeScript | SerialPort (serial and USB) | MIT |
| TypeScript | MQTT.js | MIT |
| TypeScript | Johnny-Five (robots) | MIT |
| TypeScript | Leaflet | BSD-2-Clause |
| TypeScript | MapLibre GL JS | BSD-3-Clause |
| TypeScript | AG Grid Enterprise | **De pago**: comercial |
| Java | Hibernate ORM | Apache-2.0 |
| Java | LangChain4j | Apache-2.0 |
| Java | Apache Commons Math | Apache-2.0 |
| Java | Apache POI (Excel files) | Apache-2.0 |
| Java | Apache PDFBox | Apache-2.0 |
| Java | JFreeChart | LGPL-2.1 |
| Java | libGDX | Apache-2.0 |
| Java | FlatLaf | Apache-2.0 |
| Java | Bootstrap | MIT |
| Java | jSerialComm (serial and USB) | Apache-2.0 / LGPL-3.0 |
| Java | Eclipse Paho MQTT | EPL-2.0 / BSD-3-Clause |
| Java | JXMapViewer2 | LGPL-2.1 |
| Java | Leaflet | BSD-2-Clause |
| Rust | Serde | MIT / Apache-2.0 |
| Rust | Tokio | MIT |
| Rust | SQLx | MIT / Apache-2.0 |
| Rust | rusqlite | MIT |
| Rust | reqwest | MIT / Apache-2.0 |
| Rust | tracing | MIT |
| Rust | Polars | MIT |
| Rust | ndarray | MIT / Apache-2.0 |
| Rust | nalgebra | Apache-2.0 |
| Rust | Candle | MIT / Apache-2.0 |
| Rust | Rayon | MIT / Apache-2.0 |
| Rust | Plotters | MIT |
| Rust | egui_plot | MIT / Apache-2.0 |
| Rust | Bevy | MIT / Apache-2.0 |
| Rust | rodio | MIT / Apache-2.0 |
| Rust | rust_xlsxwriter (Excel files) | MIT / Apache-2.0 |
| Rust | printpdf | MIT |
| Rust | Bootstrap | MIT |
| Rust | serialport (serial and USB) | MPL-2.0 |
| Rust | rumqttc (MQTT) | Apache-2.0 |
| Rust | Walkers | MIT |
| Rust | Leaflet | BSD-2-Clause |

## Apéndice E. Las palabras de la interfaz

Las palabras de la interfaz en inglés, como en las imágenes, y en español, cuando se elige este idioma arriba a la derecha.

| English | Español |
| --- | --- |
| ACTIONS | ACCIONES |
| ADD OR CHANGE | AÑADIR O CAMBIAR |
| ADD READY-MADE SCREENS | AÑADIR PANTALLAS LISTAS |
| ADD TO PROJECT | AÑADIR |
| ADD TO THE NEW PROJECT | AÑADIR AL PROYECTO NUEVO |
| ADD TO THE PROJECT | AÑADIR AL PROYECTO |
| AGENTS | AGENTES |
| AI | IA |
| ALL GROUPS | TODOS LOS GRUPOS |
| ANOTHER QUESTION | OTRA PREGUNTA |
| APPLICATIONS | APLICACIONES |
| ASK AI TO FIX | CORREGIR CON IA |
| Ask an AI for help | Pedir ayuda a una IA |
| BACK | ATRÁS |
| Biology | Biología |
| BROWSE | EXAMINAR |
| CallPanel | Panel de llamada |
| CANCEL | CANCELAR |
| CHECK | COMPROBAR |
| CircuitEditor | Editor de circuitos |
| CODE AGENT | AGENTE CÓDIGO |
| COLORS | COLORES |
| CLAUDE TOOLS | TOOLS CLAUDE |
| CLOSE | CERRAR |
| Communication | Comunicación |
| ContactPicker | Elegir contacto |
| CONTENT | CONTENIDO |
| ConversationList | Conversaciones |
| CREATE ITS SCREENS | CREAR SUS PANTALLAS |
| CREATE PROJECT | CREAR PROYECTO |
| CREATE REST API SERVER | CREAR SERVIDOR REST |
| CREATE THE FILE | CREAR EL ARCHIVO |
| CREATE | CREAR |
| Dark blue | Azul oscuro |
| Dark mode | Modo oscuro |
| DATA | DATOS |
| DECLINE AND QUIT | RECHAZAR Y SALIR |
| DEFINITION | DEFINICIÓN |
| DELETE FUNCTION | BORRAR FUNCIÓN |
| DELETE LINK | BORRAR ENLACE |
| DELETE SCREEN | BORRAR PANTALLA |
| DELETE THE TABLE | ELIMINAR LA TABLA |
| DELETE | ELIMINAR |
| DESIGN | DISEÑO |
| DeviceSwitch | Interruptor de dispositivo |
| DeviceTable | Tabla de dispositivos |
| DUPLICATE | DUPLICAR |
| EASY | FÁCIL |
| EASY ASSISTANCE | AYUDA FÁCIL |
| EquationEditor | Editor de ecuaciones |
| EXAMPLES | EJEMPLOS |
| EXECUTE | EJECUTAR |
| EXPERT | EXPERTO |
| EXPORT DESIGN ONLY | SOLO EL DISEÑO |
| EXPORT | EXPORTAR |
| FILE | ARCHIVO |
| FINALIZE | FINALIZAR |
| FOLDER MISSING | FALTA LA CARPETA |
| FUNCTIONS | FUNCIONES |
| GENERATE | GENERAR |
| GeometryCanvas | Figura geométrica |
| GO TO THE NEXT PAGE | IR A LA PÁGINA SIGUIENTE |
| GpsInput | Entrada GPS |
| GraphCanvas | Grafo |
| I ACCEPT | ACEPTO |
| IMPORT A PROGRAM | IMPORTAR UN PROGRAMA |
| Light blue | Azul claro |
| Light mode | Modo claro |
| MAKE SOMETHING ELSE HERE | HACER OTRA COSA AQUÍ |
| Maps | Mapas |
| NEW MODEL | NUEVO MODELO |
| CARD | FICHA |
| PUT IT IN THE FIELD | PONER EN EL CAMPO |
| SensorGauge | Indicador de sensor |
| SerialConnection | Conexión serie |
| SerialMonitor | Monitor serie |
| Show the links | Ver los enlaces |
| TRAIN AGAIN OR CHANGE | REENTRENAR O CAMBIAR |
| PLUG IT IN A SCREEN | PONER EN UNA PANTALLA |
| TOOL OF THE AGENTS | DAR A LOS AGENTES |
| OPEN ITS PAGE | ABRIR SU PÁGINA |
| OPEN IT IN OLLAMA | VER EN OLLAMA |
| VOTE | VOTO |
| Run the tests of the program first | Ejecutar antes las pruebas del programa |
| IMPORT A PROJECT | IMPORTAR UN PROYECTO |
| IMPORT THIS EXAMPLE | IMPORTAR ESTE EJEMPLO |
| IMPORT | IMPORTAR |
| IN PROGRESS | EN CURSO |
| INSTALL | INSTALAR |
| InstrumentDial | Indicador de aguja |
| LAUNCH | INICIAR |
| LEAVE FOR THE AGENT | DEJAR AL AGENTE |
| LINKS | ENLACES |
| LIST INSTALLED | VER INSTALADOS |
| LIVE PREVIEW | VISTA PREVIA EN VIVO |
| LOCK | BLOQUEAR |
| LOCKED | BLOQUEADO |
| Mathematics | Matemáticas |
| MessageBox | Cuadro de mensaje |
| MessageList | Lista de mensajes |
| MicroscopeView | Vista de microscopio |
| MODELS | MODELOS |
| NEW DATABASE | NUEVA BASE |
| NEW FIELD | NUEVO CAMPO |
| NEW FUNCTION | NUEVA FUNCIÓN |
| NEW INDEX | NUEVO ÍNDICE |
| NEW PROJECT | NUEVO PROYECTO |
| NEW TABLE | NUEVA TABLA |
| NEW VERSION | NUEVA VERSIÓN |
| NEXT | SIGUIENTE |
| NO | NO |
| NumberInput | Campo de número |
| OPEN EDITOR | ABRIR EDITOR |
| OPEN IN BROWSER | ABRIR NAVEGADOR |
| OPEN WORKSPACE | ABRIR PROYECTO |
| OPEN | ABRIR |
| OpticsBench | Banco óptico |
| OscilloscopeView | Osciloscopio |
| PACKAGE | PAQUETE |
| PALETTE | PALETA |
| Physics | Física |
| PlateGrid | Placa de pocillos |
| PopulationPlot | Curva de población |
| PresenceLight | Luz de presencia |
| PROJECT | PROYECTO |
| PROJECTS | PROYECTOS |
| PROPERTIES | PROPIEDADES |
| QuantityInput | Campo de magnitud |
| QUICK CREATION | CREACIÓN RÁPIDA |
| READ THE FILE | LEER EL ARCHIVO |
| REFRESH | ACTUALIZAR |
| REMOVE | QUITAR |
| RENAME | RENOMBRAR |
| ResultBox | Resultado |
| RUN | EJECUTAR |
| RUNNING | ACTIVA |
| SAVE | GUARDAR |
| SequenceAlignment | Alineamiento |
| SequenceEditor | Editor de secuencias |
| SIMPLE | SIMPLE |
| SOURCE FOLDER | CARPETA FUENTE |
| SpeciesTree | Árbol de especies |
| SQL OF THE DESIGN | SQL DEL DISEÑO |
| SQL | SQL |
| START AGAIN | EMPEZAR DE NUEVO |
| START TRAINING | ENTRENAR |
| START WITH THIS SCREEN | EMPEZAR CON ESTA PANTALLA |
| STOP | PARAR |
| STRUCTURE | ESTRUCTURA |
| SYNCHRONIZE | SINCRONIZAR |
| TEST | PROBAR |
| TrajectoryView | Trayectoria |
| TRY THIS FUNCTION | PROBAR ESTA FUNCIÓN |
| TRY THIS SCREEN | PROBAR ESTA PANTALLA |
| TRY | PROBAR |
| UNLOCK | LIBERAR |
| UPDATE THE FILE | ADAPTAR EL ARCHIVO |
| VectorGrid | Tabla de vectores |
| VIEW PAGE | VER LA PÁGINA |
| VIEW PROCESS | VER EL PROCESO |
| VIEW SCREEN | VER LA PANTALLA |
| VIEW | VISTA |
| VIEWER | VISOR |
| WHOLE DESIGN | TODO EL DISEÑO |
| WIDE VIEW | AMPLIA |
| WORKING PROGRAM | PROGRAMA LISTO |
| WRITE THE PROGRAM | ESCRIBIR EL PROGRAMA |
| WRITE WITH AI | ESCRIBIR CON IA |
| YES | SÍ |
| AiChat | Chat de IA |
| AiModel | Modelo de IA |
| AppBar | Barra de la app |
| ApprovalList | Aprobaciones |
| AudioMixer | Mezclador de audio |
| AuditLog | Registro de auditoría |
| BarcodeScanner | Lector de códigos |
| BiometricLogin | Acceso biométrico |
| BottomTabs | Pestañas inferiores |
| BudgetTable | Tabla de presupuesto |
| Button | Botón |
| CalendarView | Calendario |
| CameraView | Cámara |
| Chart | Gráfico |
| CheckBox | Casilla |
| ColorPanel | Colores |
| ComboBox | Lista desplegable |
| Condition | Condición |
| CurrencyConverter | Conversor de divisas |
| DataGrid | Tabla |
| DatePicker | Selector de fecha |
| DialogueBox | Cuadro de diálogo |
| DocumentList | Lista de documentos |
| Drawer | Menú lateral |
| EffectsPanel | Efectos |
| EmployeeTable | Tabla de empleados |
| Equalizer | Ecualizador |
| Event | Evento |
| ExportPanel | Panel de exportación |
| FileDialog | Diálogo de archivo |
| FileViewer | Visor de archivos |
| Finalize | Finalizar |
| FloatingButton | Botón flotante |
| FormulaEditor | Editor de fórmulas |
| FunctionPlot | Gráfica de función |
| GameCanvas | Área de juego |
| GameMenu | Menú del juego |
| GitHub repository | Repositorio de GitHub |
| HealthBar | Barra de vida |
| Heatmap | Mapa de calor |
| Histogram | Histograma |
| Hud | Info del juego |
| Image | Imagen |
| Instruction | Instrucción |
| Inventory | Inventario |
| InvoiceEditor | Editor de facturas |
| KpiTile | Indicador clave |
| Label | Etiqueta |
| LedgerTable | Libro contable |
| LevelMeter | Nivel de sonido |
| LevelSelector | Selector de nivel |
| ListBox | Lista |
| LoanCalculator | Cálculo de préstamo |
| LoginForm | Inicio de sesión |
| Loop | Bucle |
| MCP server | Servidor MCP |
| MapView | Mapa |
| MatrixGrid | Matriz |
| MediaBin | Archivos importados |
| Menu | Menú |
| Minimap | Minimapa |
| MoleculeViewer | Visor de moléculas |
| MotionSensor | Sensor de movimiento |
| Notification | Notificación |
| Objects of the project | Objetos del proyecto |
| Opened by | Abierta por |
| Panel | Panel |
| PasswordBox | Contraseña |
| PortfolioTable | Tabla de cartera |
| PrintPreview | Vista de impresión |
| ProgressBar | Barra de progreso |
| RadioButton | Botón de opción |
| RecorderPanel | Grabadora |
| RoleMatrix | Matriz de roles |
| ScatterPlot | Gráfico de dispersión |
| Scheduler | Planificador |
| ScoreBoard | Puntuaciones |
| SensorInput | Sensor |
| SettingsForm | Ajustes |
| ShareButton | Botón compartir |
| SignatureBox | Firma |
| SimulationView | Vista de simulación |
| Slider | Deslizador |
| SpectrumPlot | Espectro |
| SpriteView | Sprite |
| Start from | Partir de |
| StatisticsPanel | Estadísticas |
| StatusBar | Barra de estado |
| StockTable | Tabla de existencias |
| SubtitleEditor | Editor de subtítulos |
| SurfacePlot | Superficie 3D |
| SwipeList | Lista deslizante |
| Tabs | Pestañas |
| Text | Texto |
| TextArea | Texto largo |
| TextBox | Cuadro de texto |
| TextViewer | Visor de texto |
| TileMap | Mapa de losetas |
| Timeline | Línea de tiempo |
| TransitionsPanel | Transiciones |
| TreeView | Vista de árbol |
| UnitConverter | Conversor de unidades |
| UserTable | Tabla de usuarios |
| VideoPlayer | Reproductor de vídeo |
| VirtualJoystick | Joystick virtual |
| WaveformView | Forma de onda |
| WebRequest | Petición web |
| What it does | Qué hace |
| Working programs | Programas listos |

## Apéndice F. Las propiedades

Las propiedades de cada objeto, además de su nombre, su texto y su tamaño. Una propiedad vacía deja la elección a Claude Code.

| Objeto | PROPERTIES |
| --- | --- |
| Pantalla de una aplicación de escritorio | **Title** (Título), **Background color** (Color del fondo), **Color theme** (Tema de colores), **First screen** (Primera pantalla), **Sign-in required** (Inicio de sesión obligatorio), **Role allowed** (Rol permitido), **When it opens** (Al abrirse), **The user can resize it** (El usuario puede cambiar su tamaño), **Place at the opening** (Lugar al abrirse), **Maximized at the opening** (Maximizada al abrirse), **Close button** (Botón de cierre), **Icon** (Icono), **Background image** (Imagen de fondo), **Smallest width** (Anchura mínima), **Smallest height** (Altura mínima), **Scroll bars when needed** (Barras de desplazamiento si hacen falta), **When it closes** (Al cerrarse), **Ask before losing changes** (Preguntar antes de perder cambios), **Refresh every, in seconds** (Actualizar cada, en segundos), **Write in the log** (Escribir en el registro), **Remarks for the developer** (Observaciones para el desarrollador) |
| Enlace entre pantallas | **How it opens** (Cómo se abre), **Close the first screen** (Cerrar la primera pantalla), **The user can go back** (El usuario puede volver), **Transition** (Transición), **Values to pass, one per line** (Valores que pasar, uno por línea), **Only when** (Solo cuando), **Question before the action** (Pregunta antes de la acción), **Keyboard shortcut** (Atajo de teclado), **Role allowed** (Rol permitido), **Duration of the transition in milliseconds** (Duración de la transición en milisegundos), **Values to bring back, one per line** (Valores que se devuelven, uno por línea), **Load the second screen in advance** (Cargar antes la segunda pantalla), **Message when it is refused** (Mensaje cuando se rechaza), **Write in the log** (Escribir en el registro), **Remarks for the developer** (Observaciones para el desarrollador) |
| Todos los plugs | **Font size** (Tamaño del texto), **Bold** (Negrita), **Alignment** (Alineación), **Text color** (Color del texto), **Background color** (Color del fondo), **When the window grows** (Cuando la ventana crece), **Visible**, **Enabled** (Activado), **Tooltip** (Ayuda emergente), **Tab order** (Orden de tabulación), **Font** (Fuente), **Italic** (Cursiva), **Border color** (Color del borde), **Border thickness** (Grosor del borde), **Rounded corners** (Esquinas redondeadas), **Opacity in percent** (Opacidad en porcentaje), **Inner margin** (Margen interior), **Pointer** (Puntero), **Visible only when** (Visible solo si), **Enabled only when** (Activado solo si), **Message when the value is refused** (Mensaje cuando se rechaza el valor), **Keep the value for the next start** (Conservar el valor para el próximo inicio), **Name for screen readers** (Nombre para lectores de pantalla), **Identifier for the tests** (Identificador para las pruebas), **Remarks for the developer** (Observaciones para el desarrollador) |
| Label<br>Etiqueta | **Data shown** (Dato mostrado), **On several lines** (En varias líneas) |
| Button<br>Botón | **Question before the action** (Pregunta antes de la acción), **Keyboard shortcut** (Atajo de teclado), **Started by Enter** (Se inicia con Intro), **Role allowed** (Rol permitido) |
| TextBox<br>Cuadro de texto | **Data shown** (Dato mostrado), **Value at the start** (Valor inicial), **Hint in the empty field** (Ayuda en el campo vacío), **Required** (Obligatorio), **Read only** (Solo lectura), **Maximum length** (Longitud máxima), **Format to check** (Formato que comprobar) |
| PasswordBox<br>Contraseña | **Hint in the empty field** (Ayuda en el campo vacío), **Required** (Obligatorio), **Minimum length** (Longitud mínima) |
| TextArea<br>Texto largo | **Data shown** (Dato mostrado), **Value at the start** (Valor inicial), **Hint in the empty field** (Ayuda en el campo vacío), **Required** (Obligatorio), **Read only** (Solo lectura), **Maximum length** (Longitud máxima) |
| CheckBox<br>Casilla | **Data shown** (Dato mostrado), **Checked at the start** (Marcado al inicio) |
| RadioButton<br>Botón de opción | **Data shown** (Dato mostrado), **Checked at the start** (Marcado al inicio), **Group** (Grupo) |
| ComboBox<br>Lista desplegable | **Data shown** (Dato mostrado), **Table** (Tabla), **Items, one per line** (Elementos, uno por línea), **Value at the start** (Valor inicial), **Required** (Obligatorio), **Other values allowed** (Se permiten otros valores) |
| ListBox<br>Lista | **Table** (Tabla), **Items, one per line** (Elementos, uno por línea), **Several choices** (Varias opciones) |
| DataGrid<br>Tabla | **Table** (Tabla), **Columns, one per line** (Columnas, una por línea), **Sort by column** (Ordenar por columna), **Filter** (Filtro), **Read only** (Solo lectura), **Several choices** (Varias opciones), **Rows per page** (Filas por página) |
| TreeView<br>Vista de árbol | **Table** (Tabla), **Items, one per line** (Elementos, uno por línea), **Several choices** (Varias opciones) |
| DatePicker<br>Selector de fecha | **Data shown** (Dato mostrado), **Required** (Obligatorio), **First date** (Primera fecha), **Last date** (Última fecha) |
| Slider<br>Deslizador | **Data shown** (Dato mostrado), **Minimum** (Mínimo), **Maximum** (Máximo), **Value at the start** (Valor inicial), **Step size** (Incremento) |
| ProgressBar<br>Barra de progreso | **Data shown** (Dato mostrado), **Minimum** (Mínimo), **Maximum** (Máximo), **Value at the start** (Valor inicial) |
| Image<br>Imagen | **File** (Archivo), **Size of the image** (Tamaño de la imagen), **Description for screen readers** (Descripción para lectores de pantalla) |
| Chart<br>Gráfico | **Table** (Tabla), **Kind of chart** (Tipo de gráfico), **Horizontal axis** (Eje horizontal), **Vertical axis** (Eje vertical), **Legend** (Leyenda), **Refresh every, in seconds** (Actualizar cada, en segundos) |
| TextViewer<br>Visor de texto | **Data shown** (Dato mostrado), **Copy button** (Botón de copia) |
| Tabs<br>Pestañas | **Items, one per line** (Elementos, uno por línea) |
| FileViewer<br>Visor de archivos | **File extensions allowed** (Extensiones de archivo permitidas) |
| Scheduler<br>Planificador | **Repeat every, in seconds** (Repetir cada, en segundos), **Start with the program** (Iniciar con el programa) |
| WebRequest<br>Petición web | **Method** (Método), **Address** (Dirección), **Headers, one per line** (Encabezados, uno por línea), **Time limit in seconds** (Límite de tiempo en segundos) |
| AiModel<br>Modelo de IA | **Model** (Modelo), **Instructions** (Instrucciones), **Time limit in seconds** (Límite de tiempo en segundos) |
| AiChat<br>Chat de IA | **Model** (Modelo), **Instructions** (Instrucciones), **Keep the conversation** (Guardar la conversación) |
| Finance<br>Finanzas | **Table** (Tabla), **Read only** (Solo lectura), **Currency** (Moneda), **Decimals** (Decimales) |
| Science<br>Ciencia | **Table** (Tabla), **Unit** (Unidad), **Decimals** (Decimales), **Horizontal axis** (Eje horizontal), **Vertical axis** (Eje vertical), **Refresh every, in seconds** (Actualizar cada, en segundos) |
| Administration<br>Administración | **Table** (Tabla), **Read only** (Solo lectura), **Role allowed** (Rol permitido), **Refresh every, in seconds** (Actualizar cada, en segundos) |
| Video and audio<br>Vídeo y audio | **File** (Archivo), **Start with the program** (Iniciar con el programa), **Repeat** (Repetir), **Volume in percent** (Volumen en porcentaje) |
| Games<br>Juegos | **File** (Archivo), **Frames per second** (Imágenes por segundo) |
| SensorGauge<br>Indicador de sensor | **Data shown** (Dato mostrado), **Minimum** (Mínimo), **Maximum** (Máximo), **Value at the start** (Valor inicial) |
| DeviceSwitch<br>Interruptor de dispositivo | **Data shown** (Dato mostrado), **Checked at the start** (Marcado al inicio) |
| DeviceTable<br>Tabla de dispositivos | **Table** (Tabla), **Columns, one per line** (Columnas, una por línea), **Sort by column** (Ordenar por columna), **Filter** (Filtro), **Read only** (Solo lectura), **Several choices** (Varias opciones), **Rows per page** (Filas por página) |
| SerialConnection<br>Conexión serie | **Speed in bauds** (Velocidad en baudios), **Role allowed** (Rol permitido) |
| MapView<br>Mapa | **Table** (Tabla), **Latitude field** (Campo de la latitud), **Longitude field** (Campo de la longitud), **Name field** (Campo del nombre), **Position at the start** (Posición al inicio), **Line between the points** (Línea entre los puntos), **Map background** (Fondo del mapa), **Address of another background** (Dirección de otro fondo) |
| GpsInput<br>Entrada GPS | **Data shown** (Dato mostrado), **Value at the start** (Valor inicial), **Hint in the empty field** (Ayuda en el campo vacío), **Required** (Obligatorio), **Read only** (Solo lectura) |
| Menu<br>Menú | **Items, one per line** (Elementos, uno por línea) |
| FileDialog<br>Diálogo de archivo | **File extensions allowed** (Extensiones de archivo permitidas), **Several files** (Varios archivos) |
| Link<br>Enlace | **Address** (Dirección), **Open in a new tab** (Abrir en una pestaña nueva) |
| NavBar<br>Barra de navegación | **Items, one per line** (Elementos, uno por línea) |
| Form<br>Formulario | **Table** (Tabla), **Question before the action** (Pregunta antes de la acción) |
| FileUpload<br>Subida de archivo | **File extensions allowed** (Extensiones de archivo permitidas), **Several files** (Varios archivos), **Maximum size in MB** (Tamaño máximo en MB), **Required** (Obligatorio) |
| Mobile<br>Móvil | **Message when the permission is asked** (Mensaje al pedir el permiso) |
| Petición de una API web | **Sign-in required** (Inicio de sesión obligatorio), **Role allowed** (Rol permitido), **Request body** (Cuerpo de la petición), **Response** (Respuesta), **Success code** (Código de éxito), **Requests per minute** (Peticiones por minuto), **Keep the answer, in seconds** (Guardar la respuesta, en segundos), **Time limit in seconds** (Límite de tiempo en segundos), **Format of the answer** (Formato de la respuesta), **Error answers** (Respuestas de error), **Query parameters, one per line** (Parámetros de consulta, uno por línea), **Maximum size in MB** (Tamaño máximo en MB), **Write in the log** (Escribir en el registro), **Remarks for the developer** (Observaciones para el desarrollador) |
| Función | **When it runs** (Cuándo se ejecuta), **Repeat every, in seconds** (Repetir cada, en segundos), **In the background** (En segundo plano), **Parameters, one per line** (Parámetros, uno por línea), **Result** (Resultado), **Message when it fails** (Mensaje si falla), **Time limit in seconds** (Límite de tiempo en segundos), **Role allowed** (Rol permitido), **Only one at a time** (Solo una a la vez), **The user can stop it** (El usuario puede pararla), **Undo everything when it fails** (Deshacer todo si falla), **Example of a call and its result** (Ejemplo de una llamada y su resultado), **Write in the log** (Escribir en el registro), **Remarks for the developer** (Observaciones para el desarrollador) |
| Todos los pasos | **Keep the result as** (Guardar el resultado como), **If it fails** (Si falla), **Number of tries** (Número de intentos), **Active** (Activo), **Only when** (Solo cuando), **Wait before, in milliseconds** (Esperar antes, en milisegundos), **Message when it fails** (Mensaje si falla), **Write in the log** (Escribir en el registro), **Remarks for the developer** (Observaciones para el desarrollador) |
| Read value<br>Leer valor | **Required** (Obligatorio) |
| Set value<br>Fijar valor | **Value** (Valor) |
| Open screen<br>Abrir pantalla | **Values to pass, one per line** (Valores que pasar, uno por línea) |
| Read data<br>Leer datos | **Table** (Tabla), **Condition** (Condición), **Sort by** (Ordenar por), **Maximum number of rows** (Número máximo de filas) |
| Write data<br>Escribir datos | **Table** (Tabla), **What to write** (Qué escribir), **Values to pass, one per line** (Valores que pasar, uno por línea) |
| Delete data<br>Eliminar datos | **Table** (Tabla), **Condition** (Condición), **Question before the action** (Pregunta antes de la acción) |
| Condition<br>Condición | **Condition** (Condición) |
| Loop<br>Bucle | **For each** (Para cada), **Number of times** (Número de veces), **Stop when** (Parar cuando) |
| Calculate<br>Calcular | **Formula** (Fórmula), **Decimals** (Decimales) |
| Call API<br>Llamar a API | **Method** (Método), **Address** (Dirección), **Headers, one per line** (Encabezados, uno por línea), **Request body** (Cuerpo de la petición), **Time limit in seconds** (Límite de tiempo en segundos) |
| Ask model<br>Preguntar al modelo | **Question** (Pregunta), **Time limit in seconds** (Límite de tiempo en segundos) |
| Run agent<br>Ejecutar agente | **Question** (Pregunta), **Time limit in seconds** (Límite de tiempo en segundos) |
| Check permission<br>Comprobar permiso | **Role allowed** (Rol permitido) |
| Send email<br>Enviar correo | **To** (Para), **Subject** (Asunto), **Question before the action** (Pregunta antes de la acción) |
| Schedule task<br>Programar tarea | **Repeat every, in seconds** (Repetir cada, en segundos) |
| Compose email | **To** (Para), **Subject** (Asunto) |
| Open serial port<br>Abrir puerto serie | **Port name** (Nombre del puerto), **Speed in bauds** (Velocidad en baudios) |
| Send over serial<br>Enviar por serie | **Text to send** (Texto que se envía) |
| Read serial line<br>Leer línea serie | **Time limit in seconds** (Límite de tiempo en segundos) |
| Read sensor value<br>Leer valor de sensor | **Name of the value** (Nombre del valor), **Time limit in seconds** (Límite de tiempo en segundos) |
| Send over MQTT<br>Enviar por MQTT | **Address** (Dirección), **Topic** (Tema MQTT), **Text to send** (Texto que se envía), **User name** (Nombre de usuario), **Environment variable of the password** (Variable de entorno de la contraseña), **Time limit in seconds** (Límite de tiempo en segundos) |
| Read from MQTT<br>Leer desde MQTT | **Address** (Dirección), **Topic** (Tema MQTT), **User name** (Nombre de usuario), **Environment variable of the password** (Variable de entorno de la contraseña), **Time limit in seconds** (Límite de tiempo en segundos) |
| Read GPS position<br>Leer posición GPS | **Time limit in seconds** (Límite de tiempo en segundos) |
| Distance between points<br>Distancia entre puntos | **From** (Desde), **To** (Para) |
| Show on map<br>Mostrar en el mapa | **Position** (Posición) |
| Show message<br>Mostrar mensaje | **Message** (Mensaje), **Kind of message** (Tipo de mensaje) |
| Enlace entre pasos | **Followed when** (Se sigue cuando), **Condition** (Condición), **Priority** (Prioridad), **Wait in milliseconds** (Espera en milisegundos), **Values to pass, one per line** (Valores que pasar, uno por línea), **Active** (Activo), **Remarks for the developer** (Observaciones para el desarrollador) |
| Archivo | **Back up** (Copia de seguridad), **Copies to keep** (Copias que guardar), **Separator** (Separador), **Read only** (Solo lectura), **Create the tables** (Crear las tablas), **First rows to add** (Primeras filas que añadir), **Text encoding** (Codificación del texto), **Encrypted file** (Archivo cifrado), **Write in the log** (Escribir en el registro), **Remarks for the developer** (Observaciones para el desarrollador) |
| Servidor de bases de datos | **Port** (Puerto), **Schema** (Esquema), **User name** (Nombre de usuario), **Environment variable of the password** (Variable de entorno de la contraseña), **Encrypted connection** (Conexión cifrada), **Maximum number of connections** (Número máximo de conexiones), **Time limit in seconds** (Límite de tiempo en segundos), **Read only** (Solo lectura), **Create the tables** (Crear las tablas), **First rows to add** (Primeras filas que añadir), **Text encoding** (Codificación del texto), **Encrypted file** (Archivo cifrado), **Write in the log** (Escribir en el registro), **Remarks for the developer** (Observaciones para el desarrollador) |
