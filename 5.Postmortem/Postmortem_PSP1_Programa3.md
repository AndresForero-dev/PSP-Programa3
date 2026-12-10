# Postmortem PSP1 - Programa 3 (Regresión Lineal y Correlación)

## 1. Tiempo por Fase (minutos)

| Fase | Plan (min) | Real (min) | % Real |
| :--- | :---: | :---: | :---: |
| Planificación | — | 36 | 14 % |
| Diseño | — | 50 | 20 % |
| Código | — | 71 | 28 % |
| Revisión de Código | — | 25 | 10 % |
| Compilación | — | 13 | 5 % |
| Pruebas | — | 61 | 24 % |
| Postmortem | — | 0 (en curso) | 0 % |
| **Total** | **300 (5 h 00 min)** | **256 (4 h 16 min)** | **100 %** |

## 2. Resumen de Defectos

| Fase | Defectos Inyectados | Defectos Eliminados |
| :--- | :---: | :---: |
| Planificación | 0 | 0 |
| Diseño | 0 | 0 |
| Código | 1 | 0 |
| Revisión de Código | 0 | 0 |
| Compilación | 0 | 0 |
| Pruebas | 0 | 1 |
| Postmortem | 0 | 0 |
| **Total** | **1** | **1** |

## 3. Tamaño del Programa (LOC)

- **LOC Reales:** 303 líneas físicas válidas (`RegresionLineal_PSP1` en C# 7.3, sin vacías ni comentarios).

## 4. Propuesta de Mejora del Proceso (PIP)

- **Problema encontrado:** 125 min de interrupciones y 1 defecto en Código (aceptar líneas con más de dos datos y no confirmar al escribir `'salir'` en `xk`), corregido en Pruebas en 3 min. Tiempo real: 256 min (4 h 16 min) vs. 300 min (5 h 00 min) planeados (-15 %).
- **Propuesta de mejora:** Reducir interrupciones y validar mejor entradas y cancelaciones desde Diseño y Revisión de Código.
- **Nota / Aprendizajes:** PSP1 ayudó a mejorar el control de tiempos (-15 % de desviación) y resolver rápido el defecto de validación.
