
# Práctica de Sonido y Audio Espacial en Unity

Este repositorio contiene la resolución de la práctica de implementación de sistemas de audio en Unity. El objetivo principal ha sido explorar las capacidades del motor para gestionar sonido 3D, mezclas, efectos DSP y control de audio mediante scripting.

## Demostración en Vídeo

En este vídeo se recogen todas las escenas que se han realizado en la práctica:

[![Ver Video](https://img.youtube.com/vi/8EY72Zf59pk/0.jpg)](https://www.youtube.com/watch?v=8EY72Zf59pk)

---

## Descripción de las Tareas Realizadas

A continuación se detalla el procedimiento técnico y el resultado obtenido en cada una de las 9 tareas propuestas.

### Tarea 1: Configuración de Escena y Audio Básico
**Procedimiento:** Se configuró una escena 3D inicial con un objeto emisor. Se añadió un componente `AudioSource` configurado con *Spatial Blend* en 3D para permitir la espacialización del sonido.
**Resultado:** El audio se reproduce automáticamente en bucle al iniciar la escena, comportándose como una fuente de sonido ubicada en un punto físico del espacio.

### Tarea 2: Efecto Doppler y Atenuación
**Procedimiento:** Se implementó un script de movimiento para simular un objeto pasando a alta velocidad cerca de la cámara. Se ajustaron los parámetros de *Doppler Level*, *Spread* y las curvas de *Rolloff* (Logarítmico vs Lineal) en el `AudioSource`.
**Resultado:** Se percibe claramente el cambio de tono (frecuencia) cuando el objeto se acerca y se aleja del oyente, simulando el fenómeno físico real.

### Tarea 3: Audio Mixer y Efectos DSP
**Procedimiento:** Se creó un *Audio Mixer* maestro dividiendo la señal en varios grupos. Se aplicaron efectos DSP (como Echo y filtros de paso bajo) a canales específicos y se enrutaron las fuentes de audio a dichos grupos.
**Resultado:** Control centralizado de volúmenes y aplicación de efectos ambientales (reverberación/eco) sin modificar los archivos de audio originales.

### Tarea 4: Control de Audio por Script
**Procedimiento:** Se desarrolló un script para controlar la reproducción mediante *Inputs* de teclado. Se utilizaron los métodos `.Play()` y `.Stop()` condicionados a la lógica de movimiento del objeto.
**Resultado:** El sonido se activa y desactiva en respuesta directa a las acciones del usuario, sincronizándose con el movimiento del objeto.

### Tarea 5: Sonidos por Colisión (Física)
**Procedimiento:** Se integró el sistema de física (`Rigidbody`) con el de audio utilizando el evento `OnCollisionEnter`. Se configuró la fuente para reproducir sonidos de impacto puntuales (*One Shot*).
**Resultado:** Feedback auditivo inmediato al chocar el objeto controlado por el jugador contra otros elementos de la escena.

### Tarea 6: Dinámica de Volumen por Impacto
**Procedimiento:** Se mejoró el script de colisión calculando la magnitud de la velocidad relativa del impacto (`relativeVelocity.magnitude`). Este valor se normalizó y se usó para modular el volumen del método `PlayOneShot`.
**Resultado:** Mayor realismo físico; las caídas o golpes suaves suenan con bajo volumen, mientras que los impactos fuertes se reproducen a máxima intensidad.

### Tarea 7: Música de Fondo y Mezcla
**Procedimiento:** Se implementó un objeto dedicado para la música de fondo en bucle, enrutando su salida a un grupo independiente en el *Audio Mixer* para separarlo de los efectos de sonido (SFX).
**Resultado:** La música suena de forma continua e independiente, permitiendo ajustar su volumen sin afectar a los sonidos del juego.

### Tarea 8: Sistema de Pasos (Footsteps)
**Procedimiento:** Se creó un sistema de locomoción que detecta el movimiento y el contacto con el suelo (mediante *Raycast*). Se utilizó un *Array* de clips de audio para reproducir sonidos aleatorios a intervalos regulares.
**Resultado:** Simulación orgánica del caminar del personaje, evitando la repetición mecánica gracias a la variación aleatoria de los sonidos de los pasos.

### Tarea 9: Integración en Proyecto 2D
**Procedimiento:** Se aplicaron todos los conocimientos anteriores en un prototipo de juego 2D.
* **Organización:** Configuración de *Audio Mixer* con grupos para Música, Ambiente y SFX.
* **Feedback:** Implementación de sonidos para salto, aterrizaje, recolección de items y daño (pinchos).
* **Ambiente:** Uso de *Audio Snapshots* y *Triggers* para transiciones suaves de audio entre diferentes zonas del mapa.

**Resultado:** Un entorno sonoro completo y reactivo que mejora la inmersión y proporciona feedback vital al jugador sobre sus acciones y el estado del juego.
