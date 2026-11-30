<p align="center">
  <a href="CHANGELOG.md">English</a> · <b>Español</b>
</p>

# Historial de cambios

Todos los cambios importantes de Skywave se documentan en este archivo.

El formato se basa en [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/)
y el proyecto sigue el [versionado semántico](https://semver.org/lang/es/spec/v2.0.0.html).

## [1.1.0] - 2026-11-30

Tus favoritas, ahora también en el móvil.

### Añadido

- **Llevar al móvil**: Favoritas → Llevar al móvil muestra un código QR. Escanéalo con la cámara del
  móvil y la versión web se abre con tus favoritas añadidas. El enlace también se puede copiar. Las
  emisoras añadidas a mano y las que solo emiten por http se quedan fuera, porque la web no puede
  reproducirlas.

### Cambiado

- **Versión web**: país y género son ahora desplegables que buscan en cuanto eliges uno, deslizar el
  mini reproductor o el logo grande salta entre favoritas, y la página Reproduciendo tiene un fondo en
  movimiento, un latido con brillo mientras suena y los géneros de la emisora.

## [1.0.0] - 2026-11-30

Skywave llega a la 1.0: un primer arranque más cálido, tus propias emisoras, una versión para el
móvil y una descarga más ligera.

### Añadido

- **Pantalla de bienvenida** al abrir Skywave por primera vez: elige tu país y los géneros que te
  gustan, y Descubrir empieza con emisoras para ti. Se puede saltar, y no aparece si ya tienes
  favoritas o recientes.
- **Añade tus propias emisoras** desde la pestaña Favoritas con un nombre y su enlace (http o
  https), para emisoras que no están en el catálogo de Radio Browser.
- **Versión web para el móvil** en [ziahes.github.io/Skywave](https://ziahes.github.io/Skywave/):
  búsqueda, Descubrir, favoritas, recientes, temas y cinco idiomas. Se puede añadir a la pantalla de
  inicio y muestra la emisora en la pantalla de bloqueo.

### Cambiado

- **Descarga más ligera**: ya no se incluyen los módulos de vídeo, subtítulos y discos del motor de
  audio. La versión portable pasa de 84,3 MB a 60,2 MB.

## [0.9.0] - 2026-11-30

Skywave habla más idiomas y tiene controles más a mano.

### Añadido

- **Francés, portugués y alemán**: toda la interfaz, incluidos los ajustes del ecualizador, los atajos
  y los nombres de los temas. La primera vez, Skywave sigue el idioma del sistema si lo tiene.
- **Anterior / siguiente** en Reproduciendo y en la barra del reproductor, para saltar entre tus
  favoritas (las teclas multimedia ya lo hacían).
- **Calidad de la emisora** en Reproduciendo, por ejemplo "320 kbps · MP3", indicando cuándo Skywave
  ha cambiado a una versión mejor de la emisora.
- **Opciones del mini reproductor** en Ajustes → General: mantenerlo encima o no, tres tamaños y un
  deslizador de opacidad. La rueda del ratón sobre el mini reproductor cambia el volumen.

## [0.8.0] - 2026-11-29

Mejor sonido, emisoras que siguen funcionando y un icono renovado.

### Añadido

- **Volumen igualado**: Skywave mide lo fuerte que suena cada emisora y la sube o la baja con
  suavidad, así que cambiar de emisora ya no obliga a tocar el volumen. Un limitador suave mantiene
  limpios los picos. Se puede desactivar en Ajustes → Sonido.
- **Ecualizador de 10 bandas**: deslizadores verticales de graves a agudos (−12 a +12 dB). Los
  ajustes colocan los deslizadores como punto de partida, cada cambio se oye al momento y
  Restablecer los deja planos.
- **Mejor calidad**: cuando Radio Browser tiene la misma emisora varias veces, Skywave pone la
  versión de mejor calidad que funcione, y vuelve a la original si no arranca. Se puede desactivar en
  Ajustes → Sonido.
- **Favoritas que se arreglan solas**: una vez al día Skywave revisa tus favoritas. Un enlace que ha
  cambiado se actualiza sin avisar, y una emisora que ha dejado de funcionar se cambia por una entrada
  de la misma emisora que funcione. Si una favorita falla una y otra vez mientras la escuchas, se
  arregla y vuelve a sonar.
- **Estilos del visualizador**: Barras, Espejo, Onda, LED y Puntos, a elegir en Ajustes → General con
  una vista previa animada de cada uno. El estilo se aplica a todos los visualizadores.

### Cambiado

- **Icono nuevo**: el mismo cielo con ondas, ahora como una esfera con brillo y estrellas, y sin el
  cuadrado oscuro detrás, así que también se ve bien en barras de tareas claras.

## [0.7.0] - 2026-11-29

Emisoras nuevas por descubrir, y una forma de disfrutarlas en pantalla grande.

### Añadido

- **Descubrir**: una sección nueva con filas de emisoras elegidas para ti. "Porque te gusta…" sigue
  los géneros que más escuchas (las favoritas cuentan el doble), "Popular en…" muestra las más
  escuchadas de tu país, "Tendencias" lo que está escuchando la gente y "Sorpréndeme" emisoras al
  azar con un botón para sacar otras. Las filas se mueven de lado con flechas o Mayús + rueda, y
  Actualizar las vuelve a crear.
- **Modo ambiente**: Reproduciendo a pantalla completa en el monitor donde está Skywave, con la
  carátula en grande, un fondo que se mueve despacio, un visualizador abajo y controles que aparecen
  al mover el ratón. Esc para salir.
- **Abrir la canción** en Spotify, YouTube, YouTube Music o Apple Music: botones redondos en
  Reproduciendo abren la canción exacta, encontrada con song.link, o una búsqueda si no se encuentra.
  El menú de la barra del reproductor y el historial de canciones también abren la canción exacta.

### Cambiado

- En los desplegables de **país y género** se puede escribir para buscar, sin importar tildes ni
  mayúsculas.
- Los atajos de sección ahora son Ctrl+1…6, con Descubrir en Ctrl+2.

## [0.6.0] - 2026-11-29

Skywave ya sabe qué suena, y se nota.

### Añadido

- **Reconocimiento de canciones**: Skywave escucha unos segundos de la emisora e identifica la
  canción con Shazam. Vuelve a comprobar justo cuando la canción debería terminar, con su duración
  sacada del catálogo público de Apple, así que la canción nueva aparece casi al momento. No hace
  falta cuenta.
- **Portadas de disco** en la página Reproduciendo: la portada de la canción reconocida ocupa la
  carátula, con el logo de la emisora pequeño en la esquina y el fondo teñido con sus colores.
- **Carátula que late**: la carátula de Reproduciendo late con los graves de la música.
- **Temas de color**: además del tema original de Skywave, Amatista, Esmeralda, Brasa y Rosa, y los
  temas con ambiente Atardecer, Océano y Bosque. Se eligen en Ajustes → General y se ven al momento.
- **Actualizaciones desde la app**: Ajustes → Acerca de busca en GitHub una versión nueva y la
  instala, tanto en la versión instalada como en la portable, y vuelve a abrir Skywave.

### Cambiado

- **Logos de las emisoras**: cuando el logo falta, está roto o es diminuto, Skywave busca uno más
  grande en la web de la emisora. Los logos se guardan con más resolución y en disco, así que la
  siguiente vez cargan al momento.
- La canción que se muestra es solo la que reconoce Skywave; los textos que envían las emisoras
  (muchas veces eslóganes o avisos largos) ya no aparecen.
- Se ha quitado el texto "En directo" del reproductor y la línea de detalles de la emisora en
  Reproduciendo.

### Corregido

- Un nombre de canción largo ya no se monta encima del botón de favorita en la barra del reproductor.

## [0.5.0] - 2026-11-28

Un rediseño completo, un visualizador real y Discord.

### Añadido

- **Diseño nuevo** inspirado en Spotify: barra lateral de arriba abajo con Reproduciendo, Buscar,
  Favoritas, Recientes y Canciones, títulos grandes sobre un degradado suave y emisoras en tarjetas
  con logos grandes, botón de play al pasar el ratón y corazón de favorita.
- **Página Reproduciendo**: la carátula de la emisora en grande sobre un fondo difuminado sacado de
  su logo, con la canción, los detalles, un visualizador grande y los controles. Al poner una
  emisora desde las listas se abre sola.
- **Visualizador en tiempo real**: barras de frecuencia que siguen la música, en la barra del
  reproductor, en Reproduciendo y en el mini reproductor.
- **Discord Rich Presence**: "Escuchando Skywave" con la canción, la emisora, su logo y el tiempo
  transcurrido, con un interruptor en Ajustes.
- **Panel de ajustes** como el de Golem, con las pestañas General, Sonido, Avisos, Discord, Atajos y
  Acerca de. Los cambios se aplican al guardar, y Escape lo cierra.
- **Acerca de**, con la versión y enlaces a GitHub y Ko-fi.
- **Animaciones**: las páginas aparecen deslizándose, el panel de ajustes se abre con un zoom y las
  tarjetas crecen al pasar el ratón.

### Cambiado

- **Mini reproductor** rediseñado con esquinas redondeadas, botón de favorita y su propio
  visualizador.
- El audio lo decodifica ahora LibVLC y lo reproduce NAudio, lo que permite a Skywave analizarlo. El
  volumen lo aplica Skywave y sigue funcionando con el ecualizador.
- Los atajos Ctrl+1…5 siguen el nuevo orden de secciones, empezando por Reproduciendo.

## [0.4.0] - 2026-11-28

Skywave en tu escritorio, y un instalador de verdad.

### Añadido

- **Instalador para Windows**: acceso en el menú Inicio, acceso opcional en el escritorio, abrir al
  terminar y desinstalación desde la Configuración de Windows, que pregunta antes de borrar tus
  favoritas y ajustes.
- **Mini reproductor**: una ventana compacta y siempre encima con el logo de la emisora, la canción,
  play/stop y volumen. Se puede arrastrar a cualquier sitio y recuerda su posición. Se abre desde el
  reproductor o desde la bandeja.
- **Teclas multimedia**: Reproducir/Pausa y Detener controlan la reproducción, y Siguiente/Anterior
  cambian entre tus favoritas, incluso con Skywave oculto.
- **Avisos de canción**: con la ventana principal oculta, una pequeña tarjeta muestra cada canción
  nueva unos segundos. Al pulsarla se abre Skywave, y se puede desactivar en Ajustes.
- **Ecualizador** con los ajustes predefinidos de LibVLC, traducidos y recordados entre sesiones.

### Corregido

- La versión portable se cerraba al abrirla: el motor de audio iba metido dentro de `Skywave.exe`,
  donde no se encontraba. Ahora va en la carpeta `libvlc`, sin los archivos de 32 bits que nunca se
  usaban.

## [0.3.0] - 2026-11-28

Skywave sigue sonando en segundo plano.

### Añadido

- **Bandeja del sistema**: Skywave vive en la bandeja, con Mostrar, Reproducir/Detener y Salir, y
  un aviso con la emisora y la canción actuales. Al cerrar la ventana sigue sonando; se puede
  desactivar en Ajustes.
- **Reconexión automática**: si una emisora se corta, Skywave lo reintenta hasta cinco veces con
  esperas cada vez más largas, y muestra el progreso en el reproductor.
- **Copiar o buscar la canción**: copia la canción actual o búscala en YouTube o Spotify desde el
  reproductor.
- **Historial de canciones**: una nueva pestaña Canciones con las últimas 100 canciones, su emisora
  y su hora, y las mismas acciones para copiar y buscar.
- **Atajos de teclado**: Espacio (reproducir/detener), Ctrl+F (buscar), Ctrl+D (favorita),
  Ctrl+1…4 (pestañas), Ctrl+↑/↓ (volumen) y Ctrl+Shift+C (copiar la canción), listados en Ajustes.

## [0.2.0] - 2026-11-28

Tus emisoras, siempre a mano.

### Añadido

- **Favoritas**: un corazón en cada emisora y en el reproductor la guarda en la nueva pestaña
  Favoritas.
- **Recientes**: las últimas 30 emisoras que has escuchado, en su propia pestaña, con un botón para
  borrar el historial.
- **Reanudar al abrir**: la última emisora queda lista en el reproductor al abrir Skywave.
- **Logos de las emisoras** en la lista y en el reproductor, cargados en segundo plano. Las
  emisoras sin logo mantienen su inicial.
- **Desplegables de país y género** sacados del catálogo de Radio Browser. Los países salen en el
  idioma de la app y los géneros, ordenados por popularidad. Al elegir uno se busca al momento.

### Cambiado

- La ventana se organiza ahora en tres pestañas: Buscar, Favoritas y Recientes.
- La búsqueda por país usa ahora el código del país, y la de género la etiqueta exacta, para dar
  resultados más precisos.

## [0.1.0] - 2026-11-28

Primera versión de Skywave.

### Añadido

- **Búsqueda de emisoras** por nombre, país y género con el catálogo de Radio Browser, con cambio
  automático entre sus servidores.
- **Emisoras populares** que se cargan solas al abrir Skywave.
- **Reproducción** de radio por internet con play/stop y control de volumen.
- **Canción actual**: se muestra lo que suena cuando la emisora lo envía.
- **Interfaz bilingüe** en inglés y español, que se cambia al momento desde Ajustes. La primera
  vez, Skywave usa el idioma del sistema.
- **Memoria de ajustes**: el volumen y el idioma se guardan entre sesiones.
- Interfaz oscura e icono de Skywave.

### Seguridad

- Fijado `Tmds.DBus.Protocol` en 0.21.3 para evitar la vulnerabilidad
  [GHSA-xrw6-gwf8-vvr9](https://github.com/advisories/GHSA-xrw6-gwf8-vvr9) heredada de Avalonia.

[1.1.0]: https://github.com/Ziahes/Skywave/releases/tag/v1.1.0
[1.0.0]: https://github.com/Ziahes/Skywave/releases/tag/v1.0.0
[0.9.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.9.0
[0.8.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.8.0
[0.7.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.7.0
[0.6.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.6.0
[0.5.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.5.0
[0.4.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.4.0
[0.3.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.3.0
[0.2.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.2.0
[0.1.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.1.0
