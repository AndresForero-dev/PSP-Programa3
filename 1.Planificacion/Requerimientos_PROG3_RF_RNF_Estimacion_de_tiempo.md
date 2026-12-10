# Requerimientos y Estimación de Tiempo — Programa 3

### Requisitos Funcionales (RF)

| ID | Requisito | Criterio de aceptación |
| :--- | :--- | :--- |
| **RF 1** | El usuario debe poder ingresar o cargar pares de datos $(x_i, y_i)$ desde teclado o archivo. | Con datos válidos o un archivo existente, el programa lee los pares $(x, y)$ sin errores. |
| **RF 2** | El sistema debe calcular los parámetros de regresión lineal: pendiente ($\beta_1$) e intercepto ($\beta_0$). | Muestra $\beta_1$ y $\beta_0$ calculados a partir de los pares $(x_i, y_i)$ ingresados. |
| **RF 3** | El sistema debe calcular el coeficiente de correlación lineal de Pearson ($r$) y el coeficiente de determinación ($r^2$). | Muestra $r$ (entre $-1$ y $1$) y $r^2$ con precisión numérica clara. |
| **RF 4** | El usuario debe poder ingresar un valor de proyección $x_k$ para estimar $\hat{y}_k$. | Calcula y muestra $\hat{y}_k = \beta_0 + \beta_1 x_k$ para el valor $x_k$ indicado. |
| **RF 5** | El sistema debe presentar los resultados de forma ordenada y legible en consola. | Muestra con claridad $n$, $\beta_0$, $\beta_1$, $r$, $r^2$ y la proyección $\hat{y}_k$. |
| **RF 6** | El sistema debe avisar si faltan datos (menos de 2 pares) o si el denominador es cero (todos los $x_i$ iguales). | Muestra un mensaje claro y no lanza excepciones no controladas ni se cierra de golpe. |
| **RF 7** | El sistema debe manejar entradas no numéricas o archivos inexistentes de forma segura. | Notifica el error al usuario y permite continuar o salir limpiamente sin fallos. |

### Requisitos No Funcionales (RNF)

| ID | Requisito | Criterio de aceptación |
| :--- | :--- | :--- |
| **RNF 1** | **Exactitud:** Los cálculos estadísticos deben coincidir con el cálculo manual o en hoja de cálculo. | Conjuntos de prueba verificados a mano dan los mismos valores de $\beta_0$, $\beta_1$, $r$ y $\hat{y}_k$. |
| **RNF 2** | **Simplicidad y claridad:** El código debe estar estructurado en clases/métodos claros y fáciles de leer. | Responsabilidades separadas (lectura/validación, cálculos estadísticos y salida en consola). |
| **RNF 3** | **Compatibilidad y repetibilidad:** Compila sin errores en C# 7.3 y da igual resultado ante iguales entradas. | Dos ejecuciones con los mismos datos y $x_k$ producen exactamente los mismos resultados. |
| **RNF 4** | **Robustez:** Datos vacíos, valores inválidos o división por cero no provocan caídas del programa. | Todas las pruebas de casos borde finalizan con mensajes claros y sin excepciones. |
| **RNF 5** | **Cumplimiento PSP1:** Seguir el proceso PSP1 registrando tiempos, defectos, pruebas y Postmortem/PIP. | Todos los registros del programa quedan completos y consistentes al cierre. |

### Estimación de Tiempo — Regresión Lineal y Correlación (PSP1)

| Fase | Min planeados |
| :--- | :---: |
| Planeación | 35 |
| Diseño | 45 |
| Código | 65 |
| Compilación | 20 |
| Pruebas | 45 |
| Postmortem | 30 |
| **Subtotal** | **240** |
| Contingencia (20 %) | 48 |
| **Total planeado** | **288 min (4,8 h)** |
